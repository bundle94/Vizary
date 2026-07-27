using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IThresholdService
{
    Task<List<ThresholdDto>> GetAllAsync(CancellationToken ct = default);
    Task<ThresholdDto> CreateAsync(UpsertThresholdRequest request, CancellationToken ct = default);
    Task<ThresholdDto> UpdateAsync(Guid id, UpsertThresholdRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
