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
    IConsultationSubmissionLogRepository submissionLogRepository,
    IRuleRepository ruleRepository,
    IScoringClient scoringClient) : IConsultationService
{
    private const string FromCountryPlaceholder = "{from_selected_country_name}";
    private const string WarFactorKey = "FLAGGED_COUNTRY_WAR";
    private const string EconomicallyUnstableFactorKey = "FLAGGED_COUNTRY_ECONOMICALLY_UNSTABLE";
    private const string SanctionedFactorKey = "FLAGGED_COUNTRY_SANCTIONED";

    public async Task<ConsultationResultDto> SubmitAsync(SubmitConsultationRequest request, Guid? userId, CancellationToken ct = default)
    {
        var originCountry = await countryRepository.GetByIdAsync(request.OriginCountryId, ct)
            ?? throw new NotFoundException("Origin country not found.");

        var destinationCountry = await countryRepository.GetByIdAsync(request.DestinationCountryId, ct)
            ?? throw new NotFoundException("Destination country not found.");

        // Outright bans take precedence over everything else — the frontend already checks this
        // before ever reaching here, but that's a UX shortcut, not the source of truth.
        var matchedRule = await ruleRepository.FindMatchingActiveRuleAsync(originCountry.Id, destinationCountry.Id, ct);
        if (matchedRule is not null)
        {
            var resolvedMessage = matchedRule.Message.Replace(FromCountryPlaceholder, originCountry.Name);
            throw new ValidationAppException(resolvedMessage);
        }

        if (request.Answers.Count == 0)
        {
            throw new ValidationAppException("At least one answer is required.");
        }

        // Which questions apply is driven by the destination (where they're applying to);
        // country risk scoring below is driven by the origin (where they're from).
        var validQuestions = await questionRepository.GetActiveWithOptionsForCountryAsync(destinationCountry.Id, ct);
        var questionsById = validQuestions.ToDictionary(q => q.Id);
        var optionsById = new Dictionary<Guid, QuestionOption>();

        var factors = new List<ScoringFactorInput>();

        foreach (var answer in request.Answers)
        {
            if (!questionsById.TryGetValue(answer.QuestionId, out var question))
            {
                throw new ValidationAppException("One or more answers reference a question that does not apply to the selected destination country.");
            }

            var option = question.Options.FirstOrDefault(o => o.Id == answer.OptionId);
            if (option is null)
            {
                throw new ValidationAppException("One or more answers reference an invalid question/option pair.");
            }

            optionsById[answer.OptionId] = option;
            factors.Add(new ScoringFactorInput(answer.QuestionId.ToString(), $"{question.Text}: {option.Label}", option.ScoreValue));
        }

        var riskFactorKey = GetRiskFactorKey(originCountry.RiskCategory);
        if (riskFactorKey is not null)
        {
            var flaggedFactor = await scoringFactorRepository.GetByKeyAsync(riskFactorKey, ct);
            if (flaggedFactor is { IsActive: true })
            {
                factors.Add(new ScoringFactorInput(
                    riskFactorKey,
                    $"Country risk ({originCountry.Name} — {originCountry.RiskCategory})",
                    flaggedFactor.PointsImpact));
            }
        }

        var thresholds = await thresholdRepository.GetAllAsync(ct);
        var thresholdInputs = thresholds
            .OrderByDescending(t => t.MinScore)
            .Select(t => new ScoringThresholdInput(t.MinScore, t.MaxScore, t.Outcome.ToString(), t.Label))
            .ToList();

        var predictResponse = await scoringClient.PredictAsync(new PredictRequest(100, factors, thresholdInputs), ct);

        var completedAt = DateTime.UtcNow;
        Guid? sessionId = null;
        var persisted = false;

        await submissionLogRepository.AddAsync(
            new ConsultationSubmissionLog
            {
                Id = Guid.NewGuid(),
                CompletedAt = completedAt,
                IsGuest = !userId.HasValue,
                OriginCountryId = originCountry.Id,
                DestinationCountryId = destinationCountry.Id
            }, ct);

        if (userId.HasValue)
        {
            var session = new ConsultationSession
            {
                Id = Guid.NewGuid(),
                UserId = userId.Value,
                OriginCountryId = originCountry.Id,
                DestinationCountryId = destinationCountry.Id,
                StartedAt = completedAt,
                CompletedAt = completedAt,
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
            sessionId = session.Id;
            persisted = true;
        }

        // Single SaveChanges: the log entry (always) and the session (members only) share
        // the same DbContext, so one flush persists whichever of the two were added above.
        await submissionLogRepository.SaveChangesAsync(ct);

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
                s.OriginCountry?.Name ?? "Unknown",
                s.DestinationCountry?.Name ?? "Unknown",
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
                s.OriginCountry?.Name ?? "Unknown",
                s.DestinationCountry?.Name ?? "Unknown",
                s.CompletedAt,
                s.TotalScore,
                s.Outcome.ToString()))
            .ToList();
    }

    public Task<ConsultationStatsDto> GetStatsAsync(ConsultationStatsGranularity granularity, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return granularity switch
        {
            ConsultationStatsGranularity.Day => BuildDailyStatsAsync(now.Year, now.Month, ct),
            ConsultationStatsGranularity.Last7Days => BuildLast7DaysStatsAsync(now.Date, ct),
            ConsultationStatsGranularity.Year => BuildYearlyStatsAsync(now.Year, ct),
            _ => BuildMonthlyStatsAsync(now.Year, ct),
        };
    }

    private async Task<ConsultationStatsDto> BuildMonthlyStatsAsync(int year, CancellationToken ct)
    {
        var logs = await submissionLogRepository.FindAsync(l => l.CompletedAt.Year == year, ct);

        var buckets = Enumerable.Range(1, 12)
            .Select(month => new ConsultationStatsBucketDto(
                new DateTime(year, month, 1).ToString("MMM"),
                logs.Count(l => l.CompletedAt.Month == month && !l.IsGuest),
                logs.Count(l => l.CompletedAt.Month == month && l.IsGuest)))
            .ToList();

        return new ConsultationStatsDto(ConsultationStatsGranularity.Month.ToString(), buckets);
    }

    private async Task<ConsultationStatsDto> BuildDailyStatsAsync(int year, int month, CancellationToken ct)
    {
        var logs = await submissionLogRepository.FindAsync(l => l.CompletedAt.Year == year && l.CompletedAt.Month == month, ct);
        var daysInMonth = DateTime.DaysInMonth(year, month);

        var buckets = Enumerable.Range(1, daysInMonth)
            .Select(day => new ConsultationStatsBucketDto(
                day.ToString(),
                logs.Count(l => l.CompletedAt.Day == day && !l.IsGuest),
                logs.Count(l => l.CompletedAt.Day == day && l.IsGuest)))
            .ToList();

        return new ConsultationStatsDto(ConsultationStatsGranularity.Day.ToString(), buckets);
    }

    private async Task<ConsultationStatsDto> BuildLast7DaysStatsAsync(DateTime today, CancellationToken ct)
    {
        var start = today.AddDays(-6);
        var logs = await submissionLogRepository.FindAsync(l => l.CompletedAt.Date >= start && l.CompletedAt.Date <= today, ct);

        var buckets = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = start.AddDays(offset);
                return new ConsultationStatsBucketDto(
                    date.ToString("MMM d"),
                    logs.Count(l => l.CompletedAt.Date == date && !l.IsGuest),
                    logs.Count(l => l.CompletedAt.Date == date && l.IsGuest));
            })
            .ToList();

        return new ConsultationStatsDto(ConsultationStatsGranularity.Last7Days.ToString(), buckets);
    }

    private async Task<ConsultationStatsDto> BuildYearlyStatsAsync(int currentYear, CancellationToken ct)
    {
        var startYear = currentYear - 2;
        var logs = await submissionLogRepository.FindAsync(l => l.CompletedAt.Year >= startYear && l.CompletedAt.Year <= currentYear, ct);

        var buckets = Enumerable.Range(startYear, 3)
            .Select(year => new ConsultationStatsBucketDto(
                year.ToString(),
                logs.Count(l => l.CompletedAt.Year == year && !l.IsGuest),
                logs.Count(l => l.CompletedAt.Year == year && l.IsGuest)))
            .ToList();

        return new ConsultationStatsDto(ConsultationStatsGranularity.Year.ToString(), buckets);
    }

    public async Task<TopCountriesDto> GetTopCountriesAsync(int take = 5, CancellationToken ct = default)
    {
        var logs = await submissionLogRepository.GetAllWithCountriesAsync(ct);

        var topDestinations = logs
            .Where(l => l.DestinationCountry is not null)
            .GroupBy(l => l.DestinationCountry!.Name)
            .Select(g => new CountryTravelCountDto(g.Key, g.Count()))
            .OrderByDescending(c => c.Count)
            .ThenBy(c => c.CountryName)
            .Take(take)
            .ToList();

        var topOrigins = logs
            .Where(l => l.OriginCountry is not null)
            .GroupBy(l => l.OriginCountry!.Name)
            .Select(g => new CountryTravelCountDto(g.Key, g.Count()))
            .OrderByDescending(c => c.Count)
            .ThenBy(c => c.CountryName)
            .Take(take)
            .ToList();

        return new TopCountriesDto(topDestinations, topOrigins);
    }

    public Task<int> GetGuestConsultationCountAsync(CancellationToken ct = default) =>
        submissionLogRepository.CountGuestAsync(ct);

    private static string? GetRiskFactorKey(CountryRiskCategory category) => category switch
    {
        CountryRiskCategory.War => WarFactorKey,
        CountryRiskCategory.EconomicallyUnstable => EconomicallyUnstableFactorKey,
        CountryRiskCategory.Sanctioned => SanctionedFactorKey,
        _ => null
    };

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
            session.OriginCountry?.Name ?? "Unknown",
            session.DestinationCountry?.Name ?? "Unknown",
            session.CompletedAt,
            session.TotalScore,
            session.Outcome.ToString(),
            answerBreakdown);
    }
}
