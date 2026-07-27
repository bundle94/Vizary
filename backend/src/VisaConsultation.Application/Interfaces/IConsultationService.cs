using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IConsultationService
{
    /// <param name="userId">null when the caller is a guest — result is computed but not persisted.</param>
    Task<ConsultationResultDto> SubmitAsync(SubmitConsultationRequest request, Guid? userId, CancellationToken ct = default);
    Task<List<ConsultationHistoryItemDto>> GetMyHistoryAsync(Guid userId, CancellationToken ct = default);
    Task<ConsultationHistoryDetailDto> GetMyResultAsync(Guid userId, Guid sessionId, CancellationToken ct = default);
    Task<List<AdminConsultationSummaryDto>> GetAllForAdminAsync(CancellationToken ct = default);
}
