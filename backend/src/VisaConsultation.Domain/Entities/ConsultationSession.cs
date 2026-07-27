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
    public Guid CountryId { get; set; }
    public Country? Country { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime CompletedAt { get; set; }
    public int TotalScore { get; set; }
    public EligibilityOutcome Outcome { get; set; }

    public ICollection<ConsultationAnswer> Answers { get; set; } = new List<ConsultationAnswer>();
}
