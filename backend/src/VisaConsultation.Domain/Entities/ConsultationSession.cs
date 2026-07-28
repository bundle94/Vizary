using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Domain.Entities;

/// <summary>
/// Persisted only for authenticated members. Guest consultations are scored and
/// returned to the caller but never written here.
/// </summary>
public class ConsultationSession
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }

    /// <summary>Applicant's country of origin — drives the country-risk scoring factor.</summary>
    public Guid OriginCountryId { get; set; }
    public Country? OriginCountry { get; set; }

    /// <summary>Country the applicant is applying to — drives which country-specific questions apply.</summary>
    public Guid DestinationCountryId { get; set; }
    public Country? DestinationCountry { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime CompletedAt { get; set; }
    public int TotalScore { get; set; }
    public EligibilityOutcome Outcome { get; set; }

    public ICollection<ConsultationAnswer> Answers { get; set; } = new List<ConsultationAnswer>();
}
