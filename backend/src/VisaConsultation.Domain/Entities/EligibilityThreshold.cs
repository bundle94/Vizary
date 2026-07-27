using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Domain.Entities;

public class EligibilityThreshold
{
    public Guid Id { get; set; }
    public int MinScore { get; set; }
    public int MaxScore { get; set; }
    public EligibilityOutcome Outcome { get; set; }
    public string Label { get; set; } = string.Empty;
}
