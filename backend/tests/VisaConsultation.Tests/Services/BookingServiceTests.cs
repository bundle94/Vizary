using Moq;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class BookingServiceTests
{
    private readonly Mock<IPaymentTransactionRepository> _transactionRepository = new();
    private readonly Mock<ISchedulingPlatformRepository> _schedulingPlatformRepository = new();
    private readonly Mock<ISchedulingProvider> _schedulingProvider = new();

    public BookingServiceTests()
    {
        // Default "Calendly is the active platform" setup so every existing test keeps behaving
        // exactly as before this constructor/resolution mechanism was introduced.
        _schedulingProvider.Setup(p => p.Name).Returns("Calendly");
        _schedulingPlatformRepository
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SchedulingPlatform { Id = Guid.NewGuid(), Name = "Calendly", IsActive = true });
    }

    private BookingService BuildService() => new(
        _transactionRepository.Object,
        _schedulingPlatformRepository.Object,
        new[] { _schedulingProvider.Object });

    [Fact]
    public async Task GetSchedulingUrlAsync_UnknownReference_ThrowsUnauthorized()
    {
        _transactionRepository.Setup(r => r.GetByReferenceAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync((PaymentTransaction?)null);
        var service = BuildService();

        await Assert.ThrowsAsync<UnauthorizedAppException>(() => service.GetSchedulingUrlAsync("missing"));
    }

    [Theory]
    [InlineData(PaymentStatus.Pending)]
    [InlineData(PaymentStatus.Failed)]
    public async Task GetSchedulingUrlAsync_UnverifiedTransaction_ThrowsUnauthorized(PaymentStatus status)
    {
        var transaction = new PaymentTransaction { Id = Guid.NewGuid(), Reference = "ref-1", Status = status };
        _transactionRepository.Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>())).ReturnsAsync(transaction);
        var service = BuildService();

        await Assert.ThrowsAsync<UnauthorizedAppException>(() => service.GetSchedulingUrlAsync("ref-1"));
    }

    [Fact]
    public async Task GetSchedulingUrlAsync_VerifiedTransaction_DelegatesToProviderWithPersistedNameEmail()
    {
        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            Reference = "ref-1",
            Status = PaymentStatus.Success,
            FullName = "Verified Person",
            Email = "verified@example.com"
        };
        _transactionRepository.Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>())).ReturnsAsync(transaction);

        SchedulingPrefill? captured = null;
        _schedulingProvider
            .Setup(p => p.GetBookingUrlAsync(It.IsAny<SchedulingPrefill>(), It.IsAny<CancellationToken>()))
            .Callback<SchedulingPrefill, CancellationToken>((prefill, _) => captured = prefill)
            .ReturnsAsync("https://calendly.test/book?name=Verified+Person&email=verified%40example.com");

        var service = BuildService();
        var url = await service.GetSchedulingUrlAsync("ref-1");

        Assert.NotNull(captured);
        Assert.Equal("Verified Person", captured!.Name);
        Assert.Equal("verified@example.com", captured.Email);
        Assert.Equal("https://calendly.test/book?name=Verified+Person&email=verified%40example.com", url);
    }

    [Fact]
    public async Task GetSchedulingUrlAsync_NoActiveSchedulingPlatform_ThrowsNotFound()
    {
        var transaction = new PaymentTransaction { Id = Guid.NewGuid(), Reference = "ref-1", Status = PaymentStatus.Success };
        _transactionRepository.Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>())).ReturnsAsync(transaction);
        _schedulingPlatformRepository.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync((SchedulingPlatform?)null);

        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetSchedulingUrlAsync("ref-1"));
    }
}
