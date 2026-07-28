using Moq;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class QuestionServiceTests
{
    private static ConsultationQuestion Question(int order, params int[] optionScores)
    {
        var question = new ConsultationQuestion
        {
            Id = Guid.NewGuid(),
            Text = $"Question {order}",
            DisplayOrder = order,
            IsActive = true,
            IsGeneral = true
        };

        var i = 0;
        foreach (var score in optionScores)
        {
            question.Options.Add(new QuestionOption
            {
                Id = Guid.NewGuid(),
                QuestionId = question.Id,
                Label = $"Option {i++}",
                ScoreValue = score,
                DisplayOrder = i
            });
        }

        return question;
    }

    private static QuestionService BuildService(List<ConsultationQuestion> questions, out Mock<ICountryRepository> countryRepository)
    {
        var repo = new Mock<IConsultationQuestionRepository>();
        repo.Setup(r => r.GetActiveWithOptionsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(questions);
        countryRepository = new Mock<ICountryRepository>();
        return new QuestionService(repo.Object, countryRepository.Object);
    }

    [Fact]
    public async Task GetScoreSummaryAsync_ReturnsBalanced_WhenMaxOptionsSumTo100()
    {
        var questions = new List<ConsultationQuestion>
        {
            Question(1, 15, -10),   // max 15
            Question(2, 20, 8, -5), // max 20
            Question(3, 65, 0)      // max 65 -> total 100
        };

        var service = BuildService(questions, out _);

        var summary = await service.GetScoreSummaryAsync();

        Assert.Equal(100, summary.GeneralMaxScore);
        Assert.True(summary.GeneralIsBalanced);
        Assert.Equal(3, summary.PerQuestion.Count);
        Assert.Empty(summary.PerCountry);
    }

    [Fact]
    public async Task GetScoreSummaryAsync_ReturnsUnbalanced_WhenMaxOptionsDoNotSumTo100()
    {
        var questions = new List<ConsultationQuestion>
        {
            Question(1, 15, -10),
            Question(2, 20, 8, -5)
        };

        var service = BuildService(questions, out _);

        var summary = await service.GetScoreSummaryAsync();

        Assert.Equal(35, summary.GeneralMaxScore);
        Assert.False(summary.GeneralIsBalanced);
    }

    [Fact]
    public async Task GetScoreSummaryAsync_IncludesCountrySpecificBreakdown()
    {
        var general = Question(1, 15, -10); // general max 15
        var syria = new Country { Id = Guid.NewGuid(), Name = "Syria" };
        var countrySpecific = Question(2, 5, 0);
        countrySpecific.IsGeneral = false;
        countrySpecific.Countries.Add(syria);

        var questions = new List<ConsultationQuestion> { general, countrySpecific };

        var service = BuildService(questions, out _);

        var summary = await service.GetScoreSummaryAsync();

        Assert.Equal(15, summary.GeneralMaxScore);
        var syriaSummary = Assert.Single(summary.PerCountry);
        Assert.Equal("Syria", syriaSummary.CountryName);
        Assert.Equal(5, syriaSummary.CountrySpecificMaxScore);
        Assert.Equal(20, syriaSummary.TotalMaxScore);
        Assert.False(syriaSummary.IsBalanced);
    }
}
