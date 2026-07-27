using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class ConsultationService(
    ICountryRepository countryRepository,
    IScoringFactorRepository scoringFactorRepository,
    IConsultationQuestionRepository questionRepository,
    IEligibilityThresholdRepository thresholdRepository,
    IConsultationSessionRepository sessionRepository,
    IScoringClient scoringClient) : IConsultationService
{
    private const string FlaggedCountryFactorKey = "FLAGGED_COUNTRY";

    public async Task<ConsultationResultDto> SubmitAsync(SubmitConsultationRequest request, Guid? userId, CancellationToken ct = default)
    {
        var country = await countryRepository.GetByIdAsync(request.CountryId, ct)
            ?? throw new NotFoundException("Country not found.");

        if (request.Answers.Count == 0)
        {
            throw new ValidationAppException("At least one answer is required.");
        }

        var optionIds = request.Answers.Select(a => a.OptionId).ToList();
        var options = await questionRepository.GetOptionsByIdsAsync(optionIds, ct);
        var optionsById = options.ToDictionary(o => o.Id);

        var factors = new List<ScoringFactorInput>();

        foreach (var answer in request.Answers)
        {
            if (!optionsById.TryGetValue(answer.OptionId, out var option) || option.QuestionId != answer.QuestionId)
            {
                throw new ValidationAppException("One or more answers reference an invalid question/option pair.");
            }

            var label = option.Question is not null ? $"{option.Question.Text}: {option.Label}" : option.Label;
            factors.Add(new ScoringFactorInput(answer.QuestionId.ToString(), label, option.ScoreValue));
        }

        if (country.RiskCategory != CountryRiskCategory.None)
        {
            var flaggedFactor = await scoringFactorRepository.GetByKeyAsync(FlaggedCountryFactorKey, ct);
            if (flaggedFactor is { IsActive: true })
            {
                factors.Add(new ScoringFactorInput(
                    FlaggedCountryFactorKey,
                    $"Country risk ({country.Name} — {country.RiskCategory})",
                    flaggedFactor.PointsImpact));
            }
        }

        var thresholds = await thresholdRepository.GetAllAsync(ct);
        var thresholdInputs = thresholds
            .OrderByDescending(t => t.MinScore)
            .Select(t => new ScoringThresholdInput(t.MinScore, t.MaxScore, t.Outcome.ToString(), t.Label))
            .ToList();

        var predictResponse = await scoringClient.PredictAsync(new PredictRequest(100, factors, thresholdInputs), ct);

        Guid? sessionId = null;
        var persisted = false;

        if (userId.HasValue)
        {
            var session = new ConsultationSession
            {
                Id = Guid.NewGuid(),
                UserId = userId.Value,
                CountryId = country.Id,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow,
                TotalScore = predictResponse.NormalizedScore,
                Outcome = Enum.Parse<EligibilityOutcome>(predictResponse.Outcome)
            };

            foreach (var answer in request.Answers)
            {
                var option = optionsById[answer.OptionId];
                session.Answers.Add(new ConsultationAnswer
                {
                    Id = Guid.NewGuid(),
                    SessionId = session.Id,
                    QuestionId = answer.QuestionId,
                    OptionId = answer.OptionId,
                    ScoreAwarded = option.ScoreValue
                });
            }

            await sessionRepository.AddAsync(session, ct);
            await sessionRepository.SaveChangesAsync(ct);
            sessionId = session.Id;
            persisted = true;
        }

        return new ConsultationResultDto(
            sessionId,
            predictResponse.NormalizedScore,
            predictResponse.Outcome,
            predictResponse.OutcomeLabel,
            predictResponse.Breakdown.Select(b => new ScoreBreakdownItemDto(b.Label, b.Points)).ToList(),
            persisted);
    }

    public async Task<List<ConsultationHistoryItemDto>> GetMyHistoryAsync(Guid userId, CancellationToken ct = default)
    {
        var sessions = await sessionRepository.GetByUserIdAsync(userId, ct);
        return sessions
            .OrderByDescending(s => s.CompletedAt)
            .Select(s => new ConsultationHistoryItemDto(
                s.Id,
                s.Country?.Name ?? "Unknown",
                s.CompletedAt,
                s.TotalScore,
                s.Outcome.ToString()))
            .ToList();
    }

    public async Task<ConsultationHistoryDetailDto> GetMyResultAsync(Guid userId, Guid sessionId, CancellationToken ct = default)
    {
        var session = await sessionRepository.GetByIdWithDetailsAsync(sessionId, ct)
            ?? throw new NotFoundException("Consultation result not found.");

        if (session.UserId != userId)
        {
            throw new NotFoundException("Consultation result not found.");
        }

        return BuildDetail(session);
    }

    public async Task<List<AdminConsultationSummaryDto>> GetAllForAdminAsync(CancellationToken ct = default)
    {
        var sessions = await sessionRepository.GetAllWithDetailsAsync(ct);
        return sessions
            .OrderByDescending(s => s.CompletedAt)
            .Select(s => new AdminConsultationSummaryDto(
                s.Id,
                s.User?.Email ?? "Unknown",
                s.User?.FullName ?? "Unknown",
                s.Country?.Name ?? "Unknown",
                s.CompletedAt,
                s.TotalScore,
                s.Outcome.ToString()))
            .ToList();
    }

    private static ConsultationHistoryDetailDto BuildDetail(ConsultationSession session)
    {
        var answerBreakdown = session.Answers
            .Select(a => new ScoreBreakdownItemDto(
                a.Question is not null && a.Option is not null ? $"{a.Question.Text}: {a.Option.Label}" : "Answer",
                a.ScoreAwarded))
            .ToList();

        var otherPoints = session.TotalScore - answerBreakdown.Sum(b => b.Points);
        if (otherPoints != 0)
        {
            answerBreakdown.Add(new ScoreBreakdownItemDto("Country & other factors", otherPoints));
        }

        return new ConsultationHistoryDetailDto(
            session.Id,
            session.Country?.Name ?? "Unknown",
            session.CompletedAt,
            session.TotalScore,
            session.Outcome.ToString(),
            answerBreakdown);
    }
}
