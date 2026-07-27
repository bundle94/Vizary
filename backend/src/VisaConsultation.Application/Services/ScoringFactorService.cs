using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Application.Services;

public class ScoringFactorService(IScoringFactorRepository repository) : IScoringFactorService
{
    public async Task<List<ScoringFactorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var factors = await repository.GetAllAsync(ct);
        return factors
            .OrderBy(f => f.Key)
            .Select(f => new ScoringFactorDto(f.Id, f.Key, f.Description, f.PointsImpact, f.IsActive))
            .ToList();
    }

    public async Task<ScoringFactorDto> UpdateAsync(Guid id, UpdateScoringFactorRequest request, CancellationToken ct = default)
    {
        var factor = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Scoring factor not found.");

        factor.Description = request.Description.Trim();
        factor.PointsImpact = request.PointsImpact;
        factor.IsActive = request.IsActive;

        repository.Update(factor);
        await repository.SaveChangesAsync(ct);

        return new ScoringFactorDto(factor.Id, factor.Key, factor.Description, factor.PointsImpact, factor.IsActive);
    }
}
