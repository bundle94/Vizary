using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IScoringFactorService
{
    Task<List<ScoringFactorDto>> GetAllAsync(CancellationToken ct = default);
    Task<ScoringFactorDto> UpdateAsync(Guid id, UpdateScoringFactorRequest request, CancellationToken ct = default);
}
