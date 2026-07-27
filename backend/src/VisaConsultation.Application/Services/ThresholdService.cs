using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class ThresholdService(IEligibilityThresholdRepository repository) : IThresholdService
{
    public async Task<List<ThresholdDto>> GetAllAsync(CancellationToken ct = default)
    {
        var thresholds = await repository.GetAllAsync(ct);
        return thresholds
            .OrderByDescending(t => t.MinScore)
            .Select(ToDto)
            .ToList();
    }

    public async Task<ThresholdDto> CreateAsync(UpsertThresholdRequest request, CancellationToken ct = default)
    {
        ValidateRange(request);

        var threshold = new EligibilityThreshold
        {
            Id = Guid.NewGuid(),
            MinScore = request.MinScore,
            MaxScore = request.MaxScore,
            Outcome = ParseOutcome(request.Outcome),
            Label = request.Label.Trim()
        };

        await repository.AddAsync(threshold, ct);
        await repository.SaveChangesAsync(ct);
        return ToDto(threshold);
    }

    public async Task<ThresholdDto> UpdateAsync(Guid id, UpsertThresholdRequest request, CancellationToken ct = default)
    {
        ValidateRange(request);

        var threshold = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Threshold not found.");

        threshold.MinScore = request.MinScore;
        threshold.MaxScore = request.MaxScore;
        threshold.Outcome = ParseOutcome(request.Outcome);
        threshold.Label = request.Label.Trim();

        repository.Update(threshold);
        await repository.SaveChangesAsync(ct);
        return ToDto(threshold);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var threshold = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Threshold not found.");

        repository.Remove(threshold);
        await repository.SaveChangesAsync(ct);
    }

    private static void ValidateRange(UpsertThresholdRequest request)
    {
        if (request.MinScore < 0 || request.MaxScore > 100 || request.MinScore > request.MaxScore)
        {
            throw new ValidationAppException("Threshold range must satisfy 0 <= MinScore <= MaxScore <= 100.");
        }
    }

    private static EligibilityOutcome ParseOutcome(string value)
    {
        if (!Enum.TryParse<EligibilityOutcome>(value, true, out var parsed))
        {
            throw new ValidationAppException($"Unknown outcome '{value}'.");
        }
        return parsed;
    }

    private static ThresholdDto ToDto(EligibilityThreshold t) => new(t.Id, t.MinScore, t.MaxScore, t.Outcome.ToString(), t.Label);
}
