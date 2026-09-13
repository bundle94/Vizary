namespace VisaConsultation.Infrastructure.ExternalServices;

public class FlutterwaveSettings
{
    public const string SectionName = "Flutterwave";

    public string SecretKey { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.flutterwave.com/v3";
    public string RedirectUrl { get; set; } = string.Empty;
}
