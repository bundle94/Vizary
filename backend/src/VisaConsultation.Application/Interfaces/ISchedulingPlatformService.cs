using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface ISchedulingPlatformService
{
    Task<List<SchedulingPlatformDto>> GetAllAsync(CancellationToken ct = default);
    Task ActivateAsync(Guid id, CancellationToken ct = default);
}
