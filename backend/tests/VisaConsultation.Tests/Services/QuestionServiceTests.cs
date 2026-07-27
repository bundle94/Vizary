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
            IsActive = true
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

    [Fact]
    public async Task GetScoreSummaryAsync_ReturnsBalanced_WhenMaxOptionsSumTo100()
    {
        var questions = new List<ConsultationQuestion>
        {
            Question(1, 15, -10),   // max 15
            Question(2, 20, 8, -5), // max 20
            Question(3, 65, 0)      // max 65 -> total 100
        };

        var repo = new Mock<IConsultationQuestionRepository>();
        repo.Setup(r => r.GetActiveWithOptionsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(questions);

        var service = new QuestionService(repo.Object);

        var summary = await service.GetScoreSummaryAsync();

        Assert.Equal(100, summary.TotalMaxScore);
        Assert.True(summary.IsBalanced);
        Assert.Equal(3, summary.PerQuestion.Count);
    }

    [Fact]
    public async Task GetScoreSummaryAsync_ReturnsUnbalanced_WhenMaxOptionsDoNotSumTo100()
    {
        var questions = new List<ConsultationQuestion>
        {
            Question(1, 15, -10),
            Question(2, 20, 8, -5)
        };

        var repo = new Mock<IConsultationQuestionRepository>();
        repo.Setup(r => r.GetActiveWithOptionsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(questions);

        var service = new QuestionService(repo.Object);

        var summary = await service.GetScoreSummaryAsync();

        Assert.Equal(35, summary.TotalMaxScore);
        Assert.False(summary.IsBalanced);
    }
}
