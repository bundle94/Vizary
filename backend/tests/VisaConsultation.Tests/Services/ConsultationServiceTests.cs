using Moq;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class ConsultationServiceTests
{
    private readonly Mock<ICountryRepository> _countryRepository = new();
    private readonly Mock<IScoringFactorRepository> _scoringFactorRepository = new();
    private readonly Mock<IConsultationQuestionRepository> _questionRepository = new();
    private readonly Mock<IEligibilityThresholdRepository> _thresholdRepository = new();
    private readonly Mock<IConsultationSessionRepository> _sessionRepository = new();
    private readonly Mock<IConsultationSubmissionLogRepository> _submissionLogRepository = new();
    private readonly Mock<IRuleRepository> _ruleRepository = new();
    private readonly Mock<IScoringClient> _scoringClient = new();

    private ConsultationService BuildService() => new(
        _countryRepository.Object,
        _scoringFactorRepository.Object,
        _questionRepository.Object,
        _thresholdRepository.Object,
        _sessionRepository.Object,
        _submissionLogRepository.Object,
        _ruleRepository.Object,
        _scoringClient.Object);

    private void SetupCountry(Country country) =>
        _countryRepository.Setup(r => r.GetByIdAsync(country.Id, It.IsAny<CancellationToken>())).ReturnsAsync(country);

    private (ConsultationQuestion question, QuestionOption option) SetupSingleAnswerOption(int score)
    {
        var question = new ConsultationQuestion { Id = Guid.NewGuid(), Text = "Are you employed?", IsActive = true, IsGeneral = true };
        var option = new QuestionOption { Id = Guid.NewGuid(), QuestionId = question.Id, Question = question, Label = "No", ScoreValue = score };
        question.Options.Add(option);

        _questionRepository
            .Setup(r => r.GetActiveWithOptionsForCountryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([question]);

        _thresholdRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        return (question, option);
    }

    [Fact]
    public async Task SubmitAsync_Guest_DoesNotPersistSession()
    {
        var country = new Country { Id = Guid.NewGuid(), Name = "United States", RiskCategory = CountryRiskCategory.None };
        SetupCountry(country);

        var (question, option) = SetupSingleAnswerOption(-10);

        _scoringClient
            .Setup(c => c.PredictAsync(It.IsAny<PredictRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PredictResponse(-10, 0, "NotEligible", "Not Currently Eligible", []));

        var service = BuildService();
        var request = new SubmitConsultationRequest(country.Id, country.Id, [new ConsultationAnswerRequest(question.Id, option.Id)]);

        var result = await service.SubmitAsync(request, userId: null);

        Assert.False(result.Persisted);
        Assert.Null(result.SessionId);
        _sessionRepository.Verify(r => r.AddAsync(It.IsAny<ConsultationSession>(), It.IsAny<CancellationToken>()), Times.Never);

        // Guest submissions still get an anonymous completion log entry, for admin analytics.
        _submissionLogRepository.Verify(r => r.AddAsync(
            It.Is<ConsultationSubmissionLog>(l => l.IsGuest),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitAsync_Member_PersistsSessionWithAnswers_RiskComesFromOriginNotDestination()
    {
        var origin = new Country { Id = Guid.NewGuid(), Name = "Syria", RiskCategory = CountryRiskCategory.War };
        var destination = new Country { Id = Guid.NewGuid(), Name = "Canada", RiskCategory = CountryRiskCategory.None };
        SetupCountry(origin);
        SetupCountry(destination);

        var flaggedFactor = new ScoringFactor { Id = Guid.NewGuid(), Key = "FLAGGED_COUNTRY_WAR", PointsImpact = -10, IsActive = true };
        _scoringFactorRepository.Setup(r => r.GetByKeyAsync("FLAGGED_COUNTRY_WAR", It.IsAny<CancellationToken>())).ReturnsAsync(flaggedFactor);

        var (question, option) = SetupSingleAnswerOption(15);

        PredictRequest? capturedRequest = null;
        _scoringClient
            .Setup(c => c.PredictAsync(It.IsAny<PredictRequest>(), It.IsAny<CancellationToken>()))
            .Callback<PredictRequest, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new PredictResponse(5, 5, "NotEligible", "Not Currently Eligible", []));

        var service = BuildService();
        var userId = Guid.NewGuid();
        var request = new SubmitConsultationRequest(origin.Id, destination.Id, [new ConsultationAnswerRequest(question.Id, option.Id)]);

        var result = await service.SubmitAsync(request, userId);

        Assert.True(result.Persisted);
        Assert.NotNull(result.SessionId);

        // Country risk factor (-10, war-specific) comes from the origin (Syria, War), not the destination (Canada, None).
        Assert.NotNull(capturedRequest);
        Assert.Contains(capturedRequest!.Factors, f => f.Key == "FLAGGED_COUNTRY_WAR" && f.Points == -10);

        // Which questions apply is resolved against the destination, not the origin.
        _questionRepository.Verify(r => r.GetActiveWithOptionsForCountryAsync(destination.Id, It.IsAny<CancellationToken>()), Times.Once);

        _sessionRepository.Verify(r => r.AddAsync(
            It.Is<ConsultationSession>(s =>
                s.UserId == userId &&
                s.OriginCountryId == origin.Id &&
                s.DestinationCountryId == destination.Id &&
                s.Answers.Count == 1),
            It.IsAny<CancellationToken>()), Times.Once);
        _submissionLogRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _submissionLogRepository.Verify(r => r.AddAsync(
            It.Is<ConsultationSubmissionLog>(l => !l.IsGuest),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(CountryRiskCategory.War, "FLAGGED_COUNTRY_WAR", -10)]
    [InlineData(CountryRiskCategory.EconomicallyUnstable, "FLAGGED_COUNTRY_ECONOMICALLY_UNSTABLE", -5)]
    [InlineData(CountryRiskCategory.Sanctioned, "FLAGGED_COUNTRY_SANCTIONED", -15)]
    public async Task SubmitAsync_AppliesTheFactorMatchingTheOriginsRiskCategory(CountryRiskCategory riskCategory, string expectedKey, int points)
    {
        var origin = new Country { Id = Guid.NewGuid(), Name = "Test Origin", RiskCategory = riskCategory };
        SetupCountry(origin);

        var factor = new ScoringFactor { Id = Guid.NewGuid(), Key = expectedKey, PointsImpact = points, IsActive = true };
        _scoringFactorRepository.Setup(r => r.GetByKeyAsync(expectedKey, It.IsAny<CancellationToken>())).ReturnsAsync(factor);

        var (question, option) = SetupSingleAnswerOption(10);

        PredictRequest? capturedRequest = null;
        _scoringClient
            .Setup(c => c.PredictAsync(It.IsAny<PredictRequest>(), It.IsAny<CancellationToken>()))
            .Callback<PredictRequest, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new PredictResponse(0, 0, "NotEligible", "Not Currently Eligible", []));

        var service = BuildService();
        var request = new SubmitConsultationRequest(origin.Id, origin.Id, [new ConsultationAnswerRequest(question.Id, option.Id)]);

        await service.SubmitAsync(request, userId: null);

        Assert.NotNull(capturedRequest);
        Assert.Contains(capturedRequest!.Factors, f => f.Key == expectedKey && f.Points == points);
    }

    [Fact]
    public async Task SubmitAsync_MatchingActiveRule_ThrowsValidationExceptionWithResolvedMessage_AndNeverCallsScoringClient()
    {
        var origin = new Country { Id = Guid.NewGuid(), Name = "Iran", RiskCategory = CountryRiskCategory.None };
        var destination = new Country { Id = Guid.NewGuid(), Name = "United States", RiskCategory = CountryRiskCategory.None };
        SetupCountry(origin);
        SetupCountry(destination);

        var rule = new Rule
        {
            Id = Guid.NewGuid(),
            Key = "USA_BANNED_LIST",
            ToCountryId = destination.Id,
            Message = "Your originating country {from_selected_country_name} is banned in the USA",
            IsActive = true
        };
        _ruleRepository
            .Setup(r => r.FindMatchingActiveRuleAsync(origin.Id, destination.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rule);

        var service = BuildService();
        var request = new SubmitConsultationRequest(origin.Id, destination.Id, []);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() => service.SubmitAsync(request, userId: null));

        Assert.Equal("Your originating country Iran is banned in the USA", ex.Message);
        _scoringClient.Verify(c => c.PredictAsync(It.IsAny<PredictRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        _submissionLogRepository.Verify(r => r.AddAsync(It.IsAny<ConsultationSubmissionLog>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitAsync_MismatchedQuestionOptionPair_ThrowsValidationException()
    {
        var country = new Country { Id = Guid.NewGuid(), Name = "United States", RiskCategory = CountryRiskCategory.None };
        SetupCountry(country);

        var (_, option) = SetupSingleAnswerOption(10);
        var wrongQuestionId = Guid.NewGuid();

        var service = BuildService();
        var request = new SubmitConsultationRequest(country.Id, country.Id, [new ConsultationAnswerRequest(wrongQuestionId, option.Id)]);

        await Assert.ThrowsAsync<ValidationAppException>(() => service.SubmitAsync(request, userId: null));
    }
}
