using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Infrastructure.ExternalServices;

public class CalendlySchedulingProvider : ISchedulingProvider
{
    // Calendly's API speaks snake_case JSON (start_time, event_memberships, ...).
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public string Name => "Calendly";

    private readonly HttpClient _httpClient;
    private readonly CalendlySettings _settings;

    public CalendlySchedulingProvider(HttpClient httpClient, IOptions<CalendlySettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;

        if (IsApiTokenConfigured)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiToken);
        }
    }

    private bool IsApiTokenConfigured =>
        !string.IsNullOrWhiteSpace(_settings.ApiToken)
        && !_settings.ApiToken.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase);

    // Pure URL templating — booking itself needs no API call, just ?name=&email= on the public
    // scheduling URL.
    public Task<string> GetBookingUrlAsync(SchedulingPrefill prefill, CancellationToken ct = default)
    {
        var baseUrl = _settings.SchedulingUrl;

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

    public async Task<ScheduledEventDetails> GetScheduledEventAsync(string eventUri, string? inviteeUri, CancellationToken ct = default)
    {
        // Blank or still-placeholder token: fail with the actual cause rather than letting Calendly
        // answer 401 and surfacing an opaque 500 to the customer mid-booking.
        if (!IsApiTokenConfigured)
        {
            throw new NotFoundException("Scheduling is not fully configured — a Calendly API token is required to record bookings.");
        }

        // eventUri/inviteeUri arrive from the browser, so they are treated as untrusted input:
        // anything not pointing at Calendly's own API host is rejected rather than fetched.
        var validatedEventUri = RequireCalendlyApiUri(eventUri, nameof(eventUri));

        var response = await _httpClient.GetAsync(validatedEventUri, ct);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<CalendlyResource<CalendlyEvent>>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Calendly returned an empty scheduled-event response.");

        var host = payload.Resource.EventMemberships?.FirstOrDefault()?.UserName ?? string.Empty;

        var (inviteeName, inviteeEmail) = await TryGetInviteeAsync(inviteeUri, ct);

        return new ScheduledEventDetails(
            payload.Resource.Name ?? string.Empty,
            // Calendly returns UTC instants; normalize the Kind so Npgsql stores them as timestamptz.
            DateTime.SpecifyKind(payload.Resource.StartTime, DateTimeKind.Utc),
            host,
            inviteeName,
            inviteeEmail);
    }

    // The invitee lookup is a nice-to-have (it catches the customer editing the prefilled name on
    // Calendly's page). A failure here must not sink an otherwise-good booking, so the caller
    // falls back to the values collected in our own form.
    private async Task<(string? Name, string? Email)> TryGetInviteeAsync(string? inviteeUri, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(inviteeUri))
        {
            return (null, null);
        }

        try
        {
            var validated = RequireCalendlyApiUri(inviteeUri, nameof(inviteeUri));
            var response = await _httpClient.GetAsync(validated, ct);
            if (!response.IsSuccessStatusCode)
            {
                return (null, null);
            }

            var payload = await response.Content.ReadFromJsonAsync<CalendlyResource<CalendlyInvitee>>(JsonOptions, ct);
            return (payload?.Resource.Name, payload?.Resource.Email);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or ValidationAppException)
        {
            return (null, null);
        }
    }

    private Uri RequireCalendlyApiUri(string value, string parameterName)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || !Uri.TryCreate(_settings.ApiBaseUrl, UriKind.Absolute, out var apiBase)
            || uri.Scheme != Uri.UriSchemeHttps
            || !string.Equals(uri.Host, apiBase.Host, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationAppException($"The booked slot could not be identified ({parameterName}).");
        }

        return uri;
    }

    private record CalendlyResource<T>(T Resource);

    private record CalendlyEvent(string? Name, DateTime StartTime, List<CalendlyEventMembership>? EventMemberships);

    private record CalendlyEventMembership(string? UserName, string? UserEmail);

    private record CalendlyInvitee(string? Name, string? Email);
}
