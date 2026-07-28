using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Services;

public class QuestionService(IConsultationQuestionRepository repository, ICountryRepository countryRepository) : IQuestionService
{
    public async Task<List<QuestionDto>> GetActiveQuestionsForCountryAsync(Guid countryId, CancellationToken ct = default)
    {
        var questions = await repository.GetActiveWithOptionsForCountryAsync(countryId, ct);
        return questions
            .OrderBy(q => q.DisplayOrder)
            .Select(q => new QuestionDto(
                q.Id,
                q.Text,
                q.DisplayOrder,
                q.Options.OrderBy(o => o.DisplayOrder)
                    .Select(o => new QuestionOptionDto(o.Id, o.Label, o.DisplayOrder))
                    .ToList()))
            .ToList();
    }

    public async Task<List<AdminQuestionDto>> GetAllForAdminAsync(CancellationToken ct = default)
    {
        var questions = await repository.GetAllWithOptionsAsync(ct);
        return questions.OrderBy(q => q.DisplayOrder).Select(ToAdminDto).ToList();
    }

    public async Task<AdminQuestionDto> CreateAsync(UpsertQuestionRequest request, CancellationToken ct = default)
    {
        var question = new ConsultationQuestion
        {
            Id = Guid.NewGuid(),
            Text = request.Text.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            IsGeneral = request.IsGeneral
        };

        foreach (var option in request.Options)
        {
            question.Options.Add(new QuestionOption
            {
                Id = Guid.NewGuid(),
                QuestionId = question.Id,
                Label = option.Label.Trim(),
                ScoreValue = option.ScoreValue,
                DisplayOrder = option.DisplayOrder
            });
        }

        await ApplyCountriesAsync(question, request, ct);

        await repository.AddAsync(question, ct);
        await repository.SaveChangesAsync(ct);
        return ToAdminDto(question);
    }

    public async Task<AdminQuestionDto> UpdateAsync(Guid id, UpsertQuestionRequest request, CancellationToken ct = default)
    {
        var question = await repository.GetByIdWithOptionsAsync(id, ct)
            ?? throw new NotFoundException("Question not found.");

        question.Text = request.Text.Trim();
        question.DisplayOrder = request.DisplayOrder;
        question.IsActive = request.IsActive;
        question.IsGeneral = request.IsGeneral;

        var requestedIds = request.Options.Where(o => o.Id.HasValue).Select(o => o.Id!.Value).ToHashSet();
        var toRemove = question.Options.Where(o => !requestedIds.Contains(o.Id)).ToList();
        foreach (var stale in toRemove)
        {
            question.Options.Remove(stale);
        }

        foreach (var optionRequest in request.Options)
        {
            if (optionRequest.Id.HasValue)
            {
                var existing = question.Options.FirstOrDefault(o => o.Id == optionRequest.Id.Value);
                if (existing is not null)
                {
                    existing.Label = optionRequest.Label.Trim();
                    existing.ScoreValue = optionRequest.ScoreValue;
                    existing.DisplayOrder = optionRequest.DisplayOrder;
                    continue;
                }
            }

            question.Options.Add(new QuestionOption
            {
                Id = Guid.NewGuid(),
                QuestionId = question.Id,
                Label = optionRequest.Label.Trim(),
                ScoreValue = optionRequest.ScoreValue,
                DisplayOrder = optionRequest.DisplayOrder
            });
        }

        await ApplyCountriesAsync(question, request, ct);

        repository.Update(question);
        await repository.SaveChangesAsync(ct);
        return ToAdminDto(question);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var question = await repository.GetByIdWithOptionsAsync(id, ct)
            ?? throw new NotFoundException("Question not found.");

        repository.Remove(question);
        await repository.SaveChangesAsync(ct);
    }

    public async Task<QuestionScoreSummaryDto> GetScoreSummaryAsync(CancellationToken ct = default)
    {
        var questions = await repository.GetActiveWithOptionsAsync(ct);

        var perQuestion = questions
            .Select(q => new QuestionMaxScoreDto(q.Id, q.Text, MaxScore(q), q.IsGeneral))
            .ToList();

        var generalMax = questions.Where(q => q.IsGeneral).Sum(MaxScore);

        var perCountry = questions
            .Where(q => !q.IsGeneral)
            .SelectMany(q => q.Countries.Select(c => (Country: c, Question: q)))
            .GroupBy(x => x.Country, x => x.Question)
            .Select(g =>
            {
                var countrySpecificMax = g.Sum(MaxScore);
                var total = generalMax + countrySpecificMax;
                return new CountryScoreSummaryDto(g.Key.Id, g.Key.Name, countrySpecificMax, total, total == 100);
            })
            .OrderBy(c => c.CountryName)
            .ToList();

        return new QuestionScoreSummaryDto(generalMax, generalMax == 100, perQuestion, perCountry);
    }

    private static int MaxScore(ConsultationQuestion q) => q.Options.Count == 0 ? 0 : q.Options.Max(o => o.ScoreValue);

    private async Task ApplyCountriesAsync(ConsultationQuestion question, UpsertQuestionRequest request, CancellationToken ct)
    {
        question.Countries.Clear();

        if (request.IsGeneral)
        {
            return;
        }

        if (request.CountryIds.Count == 0)
        {
            throw new ValidationAppException("Select at least one country for a country-specific question.");
        }

        var distinctIds = request.CountryIds.Distinct().ToList();
        var countries = await countryRepository.FindAsync(c => distinctIds.Contains(c.Id), ct);
        if (countries.Count != distinctIds.Count)
        {
            throw new ValidationAppException("One or more selected countries could not be found.");
        }

        foreach (var country in countries)
        {
            question.Countries.Add(country);
        }
    }

    private static AdminQuestionDto ToAdminDto(ConsultationQuestion q) => new(
        q.Id,
        q.Text,
        q.DisplayOrder,
        q.IsActive,
        q.IsGeneral,
        q.Countries.Select(c => c.Id).ToList(),
        q.Options.OrderBy(o => o.DisplayOrder)
            .Select(o => new AdminQuestionOptionDto(o.Id, o.Label, o.ScoreValue, o.DisplayOrder))
            .ToList());
}
