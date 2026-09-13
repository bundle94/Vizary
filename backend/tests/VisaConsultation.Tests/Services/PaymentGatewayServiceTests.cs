using Moq;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class PaymentGatewayServiceTests
{
    private readonly Mock<IPaymentGatewayRepository> _repository = new();

    private PaymentGatewayService BuildService() => new(_repository.Object);

    [Fact]
    public async Task ActivateAsync_ActivatesTargetAndDeactivatesEveryOtherRow()
    {
        var paystack = new PaymentGateway { Id = Guid.NewGuid(), Name = "Paystack", IsActive = true };
        var other = new PaymentGateway { Id = Guid.NewGuid(), Name = "OtherGateway", IsActive = false };
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([paystack, other]);

        var service = BuildService();
        await service.ActivateAsync(other.Id);

        Assert.False(paystack.IsActive);
        Assert.True(other.IsActive);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_UnknownId_ThrowsNotFound()
    {
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.ActivateAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ActivateAsync_NonSelectableGateway_ThrowsValidationAndChangesNothing()
    {
        var paystack = new PaymentGateway { Id = Guid.NewGuid(), Name = "Paystack", IsActive = true };
        var stripe = new PaymentGateway { Id = Guid.NewGuid(), Name = "Stripe", IsActive = false, IsSelectable = false };
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([paystack, stripe]);

        var service = BuildService();

        await Assert.ThrowsAsync<ValidationAppException>(() => service.ActivateAsync(stripe.Id));

        Assert.True(paystack.IsActive);
        Assert.False(stripe.IsActive);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
