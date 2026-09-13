using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Domain.Entities;

/// <summary>
/// A paid-for one-on-one consultation booked through the scheduling platform. Named
/// BookedConsultation rather than Consultation to avoid colliding with ConsultationSession —
/// the unrelated eligibility-quiz entity.
/// </summary>
public class BookedConsultation
{
    public Guid Id { get; set; }

    /// <summary>Who booked, as recorded by the scheduling platform (falls back to the form values).</summary>
    public string InviteeName { get; set; } = string.Empty;
    public string InviteeEmail { get; set; } = string.Empty;

    /// <summary>The scheduling platform's event-type name, e.g. "30 Minute Meeting".</summary>
    public string ConsultationType { get; set; } = string.Empty;

    /// <summary>Start of the booked slot, stored in UTC.</summary>
    public DateTime ScheduledAt { get; set; }

    /// <summary>The partner/host the slot was booked against.</summary>
    public string HostName { get; set; } = string.Empty;

    /// <summary>
    /// The scheduling platform's own event URI. Unique — doubles as the idempotency key so a
    /// re-fired "event scheduled" browser message can't create a duplicate row.
    /// </summary>
    public string SchedulingEventUri { get; set; } = string.Empty;

    /// <summary>Set once the fee is paid; matches PaymentTransaction.Reference.</summary>
    public string? PaymentReference { get; set; }

    public ConsultationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
}
