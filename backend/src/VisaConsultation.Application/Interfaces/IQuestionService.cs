using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IQuestionService
{
    Task<List<QuestionDto>> GetActiveQuestionsForCountryAsync(Guid countryId, CancellationToken ct = default);
    Task<List<AdminQuestionDto>> GetAllForAdminAsync(CancellationToken ct = default);
    Task<AdminQuestionDto> CreateAsync(UpsertQuestionRequest request, CancellationToken ct = default);
    Task<AdminQuestionDto> UpdateAsync(Guid id, UpsertQuestionRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<QuestionScoreSummaryDto> GetScoreSummaryAsync(CancellationToken ct = default);
}
