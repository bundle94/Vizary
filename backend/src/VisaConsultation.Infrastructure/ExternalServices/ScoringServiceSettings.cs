namespace VisaConsultation.Infrastructure.ExternalServices;

public class ScoringServiceSettings
{
    public const string SectionName = "ScoringService";

    public string BaseUrl { get; set; } = string.Empty;
    public string SharedSecret { get; set; } = string.Empty;
}
