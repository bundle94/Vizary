using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class PaymentService(
    IPaymentTransactionRepository transactionRepository,
    IFeeRepository feeRepository,
    IPaymentGatewayRepository paymentGatewayRepository,
    IEnumerable<IPaymentProvider> paymentProviders) : IPaymentService
{
    // Stripe is used unconditionally for these currencies, regardless of which gateway is marked
    // active in the admin Payment Gateways page — it is never part of that admin-switchable pool.
    private static readonly HashSet<string> StripeCurrencies = new(StringComparer.OrdinalIgnoreCase) { "USD", "EUR", "GBP" };
    private const string StripeProviderName = "Stripe";


    public async Task<InitializePaymentResponse> InitializeAsync(InitializePaymentApiRequest request, CancellationToken ct = default)
    {
        var fee = await feeRepository.GetByKeyAsync(request.FeeKey, ct);
        if (fee is null || !fee.IsActive)
        {
            throw new NotFoundException("This fee is not currently available.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var fullName = request.FullName.Trim();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(fullName))
        {
            throw new ValidationAppException("Name and email are required.");
        }

        var provider = await ResolveProviderAsync(fee.Currency, ct);
        var reference = $"VC-{Guid.NewGuid():N}";

        // Amount/currency come from the Fee looked up above — never from the client. This is
        // the exact value sent to the provider and the value the verify step will check against.
        var initResult = await provider.InitializeTransactionAsync(
            new InitializePaymentRequest(email, reference, fee.Amount, fee.Currency), ct);

        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            Reference = initResult.Reference,
            FeeKey = fee.Key,
            Amount = fee.Amount,
            Currency = fee.Currency,
            Email = email,
            FullName = fullName,
            Status = PaymentStatus.Pending,
            Provider = provider.Name,
            CreatedAt = DateTime.UtcNow
        };

        await transactionRepository.AddAsync(transaction, ct);
        await transactionRepository.SaveChangesAsync(ct);

        return new InitializePaymentResponse(
            initResult.Reference, initResult.AccessCode, initResult.AuthorizationUrl, initResult.PublicKey, fee.Amount, fee.Currency);
    }

    public async Task<VerifyPaymentResponse> VerifyAsync(string reference, CancellationToken ct = default)
    {
        var transaction = await transactionRepository.GetByReferenceAsync(reference, ct)
            ?? throw new NotFoundException("Payment reference not found.");

        if (transaction.Status == PaymentStatus.Success)
        {
            return new VerifyPaymentResponse(true, "success");
        }

        var provider = await ResolveProviderAsync(transaction.Currency, ct);
        var result = await provider.VerifyTransactionAsync(reference, ct);

        // "Was this actually successful" is entirely the provider's call (Paystack says "success",
        // Flutterwave says "successful", etc.) — PaymentService only cross-checks that what was
        // paid matches what we expected, not the provider's own status vocabulary.
        var verified = result.Success
            && Math.Round(result.Amount, 2) == Math.Round(transaction.Amount, 2)
            && string.Equals(result.Currency, transaction.Currency, StringComparison.OrdinalIgnoreCase);

        transaction.Status = verified ? PaymentStatus.Success : PaymentStatus.Failed;
        transaction.VerifiedAt = DateTime.UtcNow;
        transactionRepository.Update(transaction);
        await transactionRepository.SaveChangesAsync(ct);

        return new VerifyPaymentResponse(verified, result.Status);
    }

    public async Task<List<AdminPaymentDto>> GetSuccessfulPaymentsAsync(CancellationToken ct = default)
    {
        var transactions = await transactionRepository.FindAsync(t => t.Status == PaymentStatus.Success, ct);
        return transactions
            .OrderByDescending(t => t.VerifiedAt)
            .Select(t => new AdminPaymentDto(t.Reference, t.FeeKey, t.FullName, t.Email, t.Amount, t.Currency, t.VerifiedAt!.Value, t.Provider))
            .ToList();
    }

    public async Task<List<PaymentTotalDto>> GetTotalsByCurrencyAsync(CancellationToken ct = default)
    {
        var transactions = await transactionRepository.FindAsync(t => t.Status == PaymentStatus.Success, ct);
        return transactions
            .GroupBy(t => t.Currency)
            .Select(g => new PaymentTotalDto(g.Key, g.Sum(t => t.Amount)))
            .OrderBy(t => t.Currency)
            .ToList();
    }

    private async Task<IPaymentProvider> ResolveProviderAsync(string currency, CancellationToken ct)
    {
        if (StripeCurrencies.Contains(currency))
        {
            return paymentProviders.FirstOrDefault(p => p.Name == StripeProviderName)
                ?? throw new NotFoundException("Stripe is not available.");
        }

        var gateway = await paymentGatewayRepository.GetActiveAsync(ct)
            ?? throw new NotFoundException("No active payment gateway is configured.");

        return paymentProviders.FirstOrDefault(p => p.Name == gateway.Name)
            ?? throw new NotFoundException("No active payment gateway is configured.");
    }
}
