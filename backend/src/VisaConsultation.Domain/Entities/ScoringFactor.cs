namespace VisaConsultation.Domain.Entities;

/// <summary>
/// Non-question scoring inputs, e.g. the country-risk penalty (key "FLAGGED_COUNTRY").
/// Kept generic so admins can add new automatic factors without a schema change.
/// </summary>
public class ScoringFactor
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PointsImpact { get; set; }
    public bool IsActive { get; set; } = true;
}
