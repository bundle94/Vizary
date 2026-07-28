namespace VisaConsultation.Domain.Entities;

/// <summary>
/// A minimal, anonymous record written for every consultation submission (guest or member),
/// used solely to power admin analytics (e.g. saved vs. guest volume by month, most popular
/// origin/destination countries). Carries no answers, score, or identifying information —
/// guest consultations still aren't otherwise persisted anywhere. The country fields are
/// nullable because rows written before this field existed have no value to backfill.
/// </summary>
public class ConsultationSubmissionLog
{
    public Guid Id { get; set; }
    public DateTime CompletedAt { get; set; }
    public bool IsGuest { get; set; }

    public Guid? OriginCountryId { get; set; }
    public Country? OriginCountry { get; set; }

    public Guid? DestinationCountryId { get; set; }
    public Country? DestinationCountry { get; set; }
}
