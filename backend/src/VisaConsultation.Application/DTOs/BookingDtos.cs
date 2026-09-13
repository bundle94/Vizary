namespace VisaConsultation.Application.DTOs;

/// <summary>
/// Sent by the browser once the scheduling platform reports a booked slot. EventUri is the
/// platform's own opaque event identifier — everything shown to admins is fetched from the
/// platform using it, never taken from the request body.
/// </summary>
public record ScheduleConsultationRequest(string FullName, string Email, string EventUri, string? InviteeUri);

public record ScheduleConsultationResponse(Guid ConsultationId);

public record ConfirmConsultationRequest(Guid ConsultationId, string Reference);

public record AdminConsultationDto(
    string InviteeName,
    string InviteeEmail,
    string ConsultationType,
    DateTime ScheduledAt,
    string HostName,
    string PaymentReference);
