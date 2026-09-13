using Moq;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class SchedulingPlatformServiceTests
{
    private readonly Mock<ISchedulingPlatformRepository> _repository = new();

    private SchedulingPlatformService BuildService() => new(_repository.Object);

    [Fact]
    public async Task ActivateAsync_ActivatesTargetAndDeactivatesEveryOtherRow()
    {
        var calendly = new SchedulingPlatform { Id = Guid.NewGuid(), Name = "Calendly", IsActive = true };
        var other = new SchedulingPlatform { Id = Guid.NewGuid(), Name = "OtherPlatform", IsActive = false };
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([calendly, other]);

        var service = BuildService();
        await service.ActivateAsync(other.Id);

        Assert.False(calendly.IsActive);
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
}
