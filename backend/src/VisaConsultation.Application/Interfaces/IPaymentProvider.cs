using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

/// <summary>
/// Talks to the payment gateway (Paystack today). Kept separate from IPaymentService so the
/// HTTP-calling concern is swappable (e.g. a future alternate gateway) without touching
/// business logic — mirrors IScoringClient.
/// </summary>
public interface IPaymentProvider
{
    /// <summary>Matched against PaymentGateway.Name to resolve which registered provider is active.</summary>
    string Name { get; }

    Task<PaymentInitResult> InitializeTransactionAsync(InitializePaymentRequest request, CancellationToken ct = default);
    Task<PaymentVerificationResult> VerifyTransactionAsync(string reference, CancellationToken ct = default);
}
