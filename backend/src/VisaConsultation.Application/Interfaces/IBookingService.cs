using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IBookingService
{
    Task<string> GetSchedulingUrlAsync(string fullName, string email, CancellationToken ct = default);
    Task<ScheduleConsultationResponse> ScheduleAsync(ScheduleConsultationRequest request, CancellationToken ct = default);
    Task ConfirmAsync(ConfirmConsultationRequest request, CancellationToken ct = default);
    Task<List<AdminConsultationDto>> GetConfirmedConsultationsAsync(CancellationToken ct = default);
}
