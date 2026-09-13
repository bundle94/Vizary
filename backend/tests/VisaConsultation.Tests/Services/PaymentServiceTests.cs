using Moq;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class PaymentServiceTests
{
    private readonly Mock<IPaymentTransactionRepository> _transactionRepository = new();
    private readonly Mock<IFeeRepository> _feeRepository = new();
    private readonly Mock<IPaymentGatewayRepository> _paymentGatewayRepository = new();
    private readonly Mock<IPaymentProvider> _paymentProvider = new();

    public PaymentServiceTests()
    {
        // Default "Paystack is the active gateway" setup so every existing test keeps behaving
        // exactly as before this constructor/resolution mechanism was introduced. Tests that care
        // about gateway resolution itself override this.
        _paymentProvider.Setup(p => p.Name).Returns("Paystack");
        _paymentGatewayRepository
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentGateway { Id = Guid.NewGuid(), Name = "Paystack", IsActive = true });
    }

    private PaymentService BuildService() => new(
        _transactionRepository.Object,
        _feeRepository.Object,
        _paymentGatewayRepository.Object,
        new[] { _paymentProvider.Object });

    private Fee SetupFee(string key = "ONE_ON_ONE_CONSULTATION_FEE", decimal amount = 100m, string currency = "USD", bool isActive = true)
    {
        var fee = new Fee { Id = Guid.NewGuid(), Key = key, Amount = amount, Currency = currency, IsActive = isActive };
        _feeRepository.Setup(r => r.GetByKeyAsync(key, It.IsAny<CancellationToken>())).ReturnsAsync(fee);
        return fee;
    }

    [Fact]
    public async Task InitializeAsync_ResolvesAmountFromFee_NotFromClient()
    {
        var fee = SetupFee(amount: 250m, currency: "GHS");

        InitializePaymentRequest? captured = null;
        _paymentProvider
            .Setup(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()))
            .Callback<InitializePaymentRequest, CancellationToken>((req, _) => captured = req)
            .ReturnsAsync(new PaymentInitResult("ref-1", "access-1", "https://paystack.test/auth", "pk_test_1"));

        var service = BuildService();

        // InitializePaymentApiRequest has no amount/currency field at all — the client can only
        // ever choose which fee key to pay for, never how much.
        var result = await service.InitializeAsync(new InitializePaymentApiRequest(fee.Key, "guest@example.com", "Guest Person"));

        Assert.NotNull(captured);
        Assert.Equal(fee.Amount, captured!.Amount);
        Assert.Equal(fee.Currency, captured.Currency);
        Assert.Equal(fee.Amount, result.Amount);
        Assert.Equal(fee.Currency, result.Currency);

        _transactionRepository.Verify(r => r.AddAsync(
            It.Is<PaymentTransaction>(t => t.Amount == fee.Amount && t.Currency == fee.Currency && t.Status == PaymentStatus.Pending),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_UnknownFeeKey_ThrowsNotFound()
    {
        _feeRepository.Setup(r => r.GetByKeyAsync("MISSING", It.IsAny<CancellationToken>())).ReturnsAsync((Fee?)null);
        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.InitializeAsync(new InitializePaymentApiRequest("MISSING", "guest@example.com", "Guest")));
    }

    [Fact]
    public async Task InitializeAsync_InactiveFee_ThrowsNotFound()
    {
        SetupFee(isActive: false);
        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.InitializeAsync(new InitializePaymentApiRequest("ONE_ON_ONE_CONSULTATION_FEE", "guest@example.com", "Guest")));
    }

    [Fact]
    public async Task VerifyAsync_UnknownReference_ThrowsNotFound()
    {
        _transactionRepository.Setup(r => r.GetByReferenceAsync("missing-ref", It.IsAny<CancellationToken>())).ReturnsAsync((PaymentTransaction?)null);
        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.VerifyAsync("missing-ref"));
    }

    [Fact]
    public async Task VerifyAsync_ProviderReturnsMismatchedAmount_MarksFailedAndReturnsUnverified()
    {
        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(), Reference = "ref-1", Amount = 100m, Currency = "NGN", Status = PaymentStatus.Pending
        };
        _transactionRepository.Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>())).ReturnsAsync(transaction);
        _paymentProvider
            .Setup(p => p.VerifyTransactionAsync("ref-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentVerificationResult(true, "success", 50m, "NGN")); // 50.00, not 100.00

        var service = BuildService();
        var result = await service.VerifyAsync("ref-1");

        Assert.False(result.Verified);
        Assert.Equal(PaymentStatus.Failed, transaction.Status);
    }

    [Fact]
    public async Task VerifyAsync_ProviderReturnsMatchingSuccess_MarksSuccessAndReturnsVerified()
    {
        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(), Reference = "ref-1", Amount = 100m, Currency = "NGN", Status = PaymentStatus.Pending
        };
        _transactionRepository.Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>())).ReturnsAsync(transaction);
        _paymentProvider
            .Setup(p => p.VerifyTransactionAsync("ref-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentVerificationResult(true, "success", 100m, "NGN"));

        var service = BuildService();
        var result = await service.VerifyAsync("ref-1");

        Assert.True(result.Verified);
        Assert.Equal(PaymentStatus.Success, transaction.Status);
        Assert.NotNull(transaction.VerifiedAt);
    }

    [Fact]
    public async Task VerifyAsync_AlreadySuccess_DoesNotCallProviderAgain()
    {
        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(), Reference = "ref-1", Amount = 100m, Currency = "USD", Status = PaymentStatus.Success
        };
        _transactionRepository.Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>())).ReturnsAsync(transaction);

        var service = BuildService();
        var result = await service.VerifyAsync("ref-1");

        Assert.True(result.Verified);
        _paymentProvider.Verify(p => p.VerifyTransactionAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task InitializeAsync_NoActiveGateway_ThrowsNotFound()
    {
        // NGN so this actually exercises the active-gateway lookup path, not Stripe's currency routing.
        SetupFee(currency: "NGN");
        _paymentGatewayRepository.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync((PaymentGateway?)null);

        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.InitializeAsync(new InitializePaymentApiRequest("ONE_ON_ONE_CONSULTATION_FEE", "guest@example.com", "Guest")));
    }

    [Fact]
    public async Task InitializeAsync_StoresResolvedGatewayNameOnTransaction()
    {
        var fee = SetupFee(currency: "NGN");
        _paymentProvider
            .Setup(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentInitResult("ref-1", "access-1", "https://paystack.test/auth", "pk_test_1"));

        var service = BuildService();
        await service.InitializeAsync(new InitializePaymentApiRequest(fee.Key, "guest@example.com", "Guest Person"));

        _transactionRepository.Verify(r => r.AddAsync(
            It.Is<PaymentTransaction>(t => t.Provider == "Paystack"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_MultipleRegisteredProviders_ResolvesTheOneMatchingTheActiveGateway()
    {
        var fee = SetupFee(currency: "NGN");

        var flutterwaveProvider = new Mock<IPaymentProvider>();
        flutterwaveProvider.Setup(p => p.Name).Returns("Flutterwave");

        // Two providers registered (as they are in real DI once Flutterwave is added), but only
        // Flutterwave is the active gateway — Paystack's mock must never be called.
        _paymentGatewayRepository
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentGateway { Id = Guid.NewGuid(), Name = "Flutterwave", IsActive = true });
        flutterwaveProvider
            .Setup(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentInitResult("ref-1", string.Empty, "https://flutterwave.test/pay", "FLWPUBK_TEST-1"));

        var service = new PaymentService(
            _transactionRepository.Object,
            _feeRepository.Object,
            _paymentGatewayRepository.Object,
            new[] { _paymentProvider.Object, flutterwaveProvider.Object });

        await service.InitializeAsync(new InitializePaymentApiRequest(fee.Key, "guest@example.com", "Guest Person"));

        flutterwaveProvider.Verify(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        _paymentProvider.Verify(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        _transactionRepository.Verify(r => r.AddAsync(
            It.Is<PaymentTransaction>(t => t.Provider == "Flutterwave"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("EUR")]
    [InlineData("GBP")]
    public async Task InitializeAsync_StripeCurrency_AlwaysUsesStripeRegardlessOfActiveGateway(string currency)
    {
        var fee = SetupFee(currency: currency);

        // Active gateway is Paystack (default constructor setup) — Stripe must still win for these
        // currencies, and Paystack's mock must never be called.
        var stripeProvider = new Mock<IPaymentProvider>();
        stripeProvider.Setup(p => p.Name).Returns("Stripe");
        stripeProvider
            .Setup(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentInitResult("cs_test_1", string.Empty, "https://checkout.stripe.test/pay", "pk_stripe_1"));

        var service = new PaymentService(
            _transactionRepository.Object,
            _feeRepository.Object,
            _paymentGatewayRepository.Object,
            new[] { _paymentProvider.Object, stripeProvider.Object });

        await service.InitializeAsync(new InitializePaymentApiRequest(fee.Key, "guest@example.com", "Guest Person"));

        stripeProvider.Verify(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        _paymentProvider.Verify(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        _paymentGatewayRepository.Verify(r => r.GetActiveAsync(It.IsAny<CancellationToken>()), Times.Never);
        _transactionRepository.Verify(r => r.AddAsync(
            It.Is<PaymentTransaction>(t => t.Provider == "Stripe"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_NgnCurrency_UsesActiveAdminGatewayNotStripe()
    {
        var fee = SetupFee(currency: "NGN");

        var stripeProvider = new Mock<IPaymentProvider>();
        stripeProvider.Setup(p => p.Name).Returns("Stripe");

        _paymentProvider
            .Setup(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentInitResult("ref-1", "access-1", "https://paystack.test/auth", "pk_test_1"));

        var service = new PaymentService(
            _transactionRepository.Object,
            _feeRepository.Object,
            _paymentGatewayRepository.Object,
            new[] { _paymentProvider.Object, stripeProvider.Object });

        await service.InitializeAsync(new InitializePaymentApiRequest(fee.Key, "guest@example.com", "Guest Person"));

        _paymentProvider.Verify(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        stripeProvider.Verify(p => p.InitializeTransactionAsync(It.IsAny<InitializePaymentRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetTotalsByCurrencyAsync_GroupsSuccessfulPaymentsByCurrency()
    {
        var transactions = new List<PaymentTransaction>
        {
            new() { Id = Guid.NewGuid(), Reference = "r1", Amount = 100m, Currency = "NGN", Status = PaymentStatus.Success },
            new() { Id = Guid.NewGuid(), Reference = "r2", Amount = 250m, Currency = "NGN", Status = PaymentStatus.Success },
            new() { Id = Guid.NewGuid(), Reference = "r3", Amount = 50m, Currency = "USD", Status = PaymentStatus.Success },
            new() { Id = Guid.NewGuid(), Reference = "r4", Amount = 999m, Currency = "NGN", Status = PaymentStatus.Pending },
        };
        _transactionRepository
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<PaymentTransaction, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((System.Linq.Expressions.Expression<Func<PaymentTransaction, bool>> predicate, CancellationToken _) =>
                transactions.Where(predicate.Compile()).ToList());

        var service = BuildService();
        var totals = await service.GetTotalsByCurrencyAsync();

        Assert.Equal(2, totals.Count);
        Assert.Equal(350m, totals.Single(t => t.Currency == "NGN").TotalAmount);
        Assert.Equal(50m, totals.Single(t => t.Currency == "USD").TotalAmount);
    }

    [Fact]
    public async Task InitializeAsync_StripeCurrency_NoStripeProviderRegistered_ThrowsNotFound()
    {
        var fee = SetupFee(currency: "USD");
        var service = BuildService(); // only the default Paystack mock is registered, no Stripe

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.InitializeAsync(new InitializePaymentApiRequest(fee.Key, "guest@example.com", "Guest Person")));
    }
}
