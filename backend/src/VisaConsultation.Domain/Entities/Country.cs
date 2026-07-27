using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Domain.Entities;

public class Country
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IsoCode { get; set; } = string.Empty;
    public CountryRiskCategory RiskCategory { get; set; } = CountryRiskCategory.None;
}
