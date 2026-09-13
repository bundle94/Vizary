using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Services;

public class SchedulingPlatformService(ISchedulingPlatformRepository repository) : ISchedulingPlatformService
{
    public async Task<List<SchedulingPlatformDto>> GetAllAsync(CancellationToken ct = default)
    {
        var platforms = await repository.GetAllAsync(ct);
        return platforms.OrderBy(p => p.Name).Select(ToDto).ToList();
    }

    public async Task ActivateAsync(Guid id, CancellationToken ct = default)
    {
        var platforms = await repository.GetAllAsync(ct);
        if (platforms.All(p => p.Id != id))
        {
            throw new NotFoundException("Scheduling platform not found.");
        }

        foreach (var platform in platforms)
        {
            platform.IsActive = platform.Id == id;
            repository.Update(platform);
        }

        await repository.SaveChangesAsync(ct);
    }

    private static SchedulingPlatformDto ToDto(SchedulingPlatform p) => new(p.Id, p.Name, p.IsActive);
}
