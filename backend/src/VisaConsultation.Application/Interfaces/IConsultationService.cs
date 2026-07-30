using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IConsultationService
{
    /// <param name="userId">null when the caller is a guest — result is computed but not persisted.</param>
    Task<ConsultationResultDto> SubmitAsync(SubmitConsultationRequest request, Guid? userId, CancellationToken ct = default);
    Task<List<ConsultationHistoryItemDto>> GetMyHistoryAsync(Guid userId, CancellationToken ct = default);
    Task<ConsultationHistoryDetailDto> GetMyResultAsync(Guid userId, Guid sessionId, CancellationToken ct = default);
    Task<List<AdminConsultationSummaryDto>> GetAllForAdminAsync(CancellationToken ct = default);

    Task<ConsultationStatsDto> GetStatsAsync(ConsultationStatsGranularity granularity, CancellationToken ct = default);

    /// <summary>Most popular origin/destination countries across both saved and guest submissions.</summary>
    Task<TopCountriesDto> GetTopCountriesAsync(int take = 5, CancellationToken ct = default);

    /// <summary>All-time count of guest (unsaved) consultations.</summary>
    Task<int> GetGuestConsultationCountAsync(CancellationToken ct = default);
}
