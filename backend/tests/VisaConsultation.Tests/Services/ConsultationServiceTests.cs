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
    private readonly Mock<IScoringClient> _scoringClient = new();

    private ConsultationService BuildService() => new(
        _countryRepository.Object,
        _scoringFactorRepository.Object,
        _questionRepository.Object,
        _thresholdRepository.Object,
        _sessionRepository.Object,
        _scoringClient.Object);

    private (ConsultationQuestion question, QuestionOption option) SetupSingleAnswerOption(int score)
    {
        var question = new ConsultationQuestion { Id = Guid.NewGuid(), Text = "Are you employed?", IsActive = true };
        var option = new QuestionOption { Id = Guid.NewGuid(), QuestionId = question.Id, Question = question, Label = "No", ScoreValue = score };

        _questionRepository
            .Setup(r => r.GetOptionsByIdsAsync(It.IsAny<IEnumerable<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([option]);

        _thresholdRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        return (question, option);
    }

    [Fact]
    public async Task SubmitAsync_Guest_DoesNotPersistSession()
    {
        var country = new Country { Id = Guid.NewGuid(), Name = "United States", RiskCategory = CountryRiskCategory.None };
        _countryRepository.Setup(r => r.GetByIdAsync(country.Id, It.IsAny<CancellationToken>())).ReturnsAsync(country);

        var (question, option) = SetupSingleAnswerOption(-10);

        _scoringClient
            .Setup(c => c.PredictAsync(It.IsAny<PredictRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PredictResponse(-10, 0, "NotEligible", "Not Currently Eligible", []));

        var service = BuildService();
        var request = new SubmitConsultationRequest(country.Id, [new ConsultationAnswerRequest(question.Id, option.Id)]);

        var result = await service.SubmitAsync(request, userId: null);

        Assert.False(result.Persisted);
        Assert.Null(result.SessionId);
        _sessionRepository.Verify(r => r.AddAsync(It.IsAny<ConsultationSession>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitAsync_Member_PersistsSessionWithAnswers()
    {
        var country = new Country { Id = Guid.NewGuid(), Name = "Syria", RiskCategory = CountryRiskCategory.War };
        _countryRepository.Setup(r => r.GetByIdAsync(country.Id, It.IsAny<CancellationToken>())).ReturnsAsync(country);

        var flaggedFactor = new ScoringFactor { Id = Guid.NewGuid(), Key = "FLAGGED_COUNTRY", PointsImpact = -10, IsActive = true };
        _scoringFactorRepository.Setup(r => r.GetByKeyAsync("FLAGGED_COUNTRY", It.IsAny<CancellationToken>())).ReturnsAsync(flaggedFactor);

        var (question, option) = SetupSingleAnswerOption(15);

        PredictRequest? capturedRequest = null;
        _scoringClient
            .Setup(c => c.PredictAsync(It.IsAny<PredictRequest>(), It.IsAny<CancellationToken>()))
            .Callback<PredictRequest, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new PredictResponse(5, 5, "NotEligible", "Not Currently Eligible", []));

        var service = BuildService();
        var userId = Guid.NewGuid();
        var request = new SubmitConsultationRequest(country.Id, [new ConsultationAnswerRequest(question.Id, option.Id)]);

        var result = await service.SubmitAsync(request, userId);

        Assert.True(result.Persisted);
        Assert.NotNull(result.SessionId);

        // Country risk factor (-10) must be included alongside the answer factor (+15).
        Assert.NotNull(capturedRequest);
        Assert.Contains(capturedRequest!.Factors, f => f.Key == "FLAGGED_COUNTRY" && f.Points == -10);

        _sessionRepository.Verify(r => r.AddAsync(
            It.Is<ConsultationSession>(s => s.UserId == userId && s.Answers.Count == 1),
            It.IsAny<CancellationToken>()), Times.Once);
        _sessionRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitAsync_MismatchedQuestionOptionPair_ThrowsValidationException()
    {
        var country = new Country { Id = Guid.NewGuid(), Name = "United States", RiskCategory = CountryRiskCategory.None };
        _countryRepository.Setup(r => r.GetByIdAsync(country.Id, It.IsAny<CancellationToken>())).ReturnsAsync(country);

        var (_, option) = SetupSingleAnswerOption(10);
        var wrongQuestionId = Guid.NewGuid();

        var service = BuildService();
        var request = new SubmitConsultationRequest(country.Id, [new ConsultationAnswerRequest(wrongQuestionId, option.Id)]);

        await Assert.ThrowsAsync<ValidationAppException>(() => service.SubmitAsync(request, userId: null));
    }
}
