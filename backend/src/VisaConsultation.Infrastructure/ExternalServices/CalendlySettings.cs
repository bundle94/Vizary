namespace VisaConsultation.Infrastructure.ExternalServices;

public class CalendlySettings
{
    public const string SectionName = "Calendly";

    public string SchedulingUrl { get; set; } = string.Empty;

    /// <summary>
    /// Calendly Personal Access Token. Required to read back a booked slot's event type, start
    /// time and host — the embed itself only hands the browser opaque event URIs.
    /// </summary>
    public string ApiToken { get; set; } = string.Empty;

    public string ApiBaseUrl { get; set; } = "https://api.calendly.com";
}
