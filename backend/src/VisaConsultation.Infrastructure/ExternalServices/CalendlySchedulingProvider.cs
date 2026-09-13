using Microsoft.Extensions.Options;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Infrastructure.ExternalServices;

// Pure URL templating — Calendly's free tier needs no API call, just ?name=&email= on the
// public scheduling URL. Kept async-shaped to match IScoringClient/IPaymentProvider's contract
// so a future API-backed provider is a drop-in replacement.
public class CalendlySchedulingProvider(IOptions<CalendlySettings> options) : ISchedulingProvider
{
    public string Name => "Calendly";

    public Task<string> GetBookingUrlAsync(SchedulingPrefill prefill, CancellationToken ct = default)
    {
        var baseUrl = options.Value.SchedulingUrl;

        // Left as the appsettings placeholder (or otherwise not a real absolute URL), this would
        // silently hand back a relative "path" — the browser resolves that against the current
        // page and loads the SPA itself inside the booking iframe, a confusing symptom two layers
        // removed from "nobody configured Calendly yet." Fail loudly here instead.
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out _))
        {
            throw new NotFoundException("Scheduling is not configured yet.");
        }

        var separator = baseUrl.Contains('?') ? "&" : "?";
        var url = $"{baseUrl}{separator}name={Uri.EscapeDataString(prefill.Name)}&email={Uri.EscapeDataString(prefill.Email)}";
        return Task.FromResult(url);
    }
}
