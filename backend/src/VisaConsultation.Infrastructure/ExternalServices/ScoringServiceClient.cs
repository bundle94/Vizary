using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Infrastructure.ExternalServices;

public class ScoringServiceClient : IScoringClient
{
    // The Python service speaks camelCase JSON; be explicit rather than relying on
    // HttpClient's PascalCase-by-default System.Text.Json settings.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public ScoringServiceClient(HttpClient httpClient, IOptions<ScoringServiceSettings> options)
    {
        _httpClient = httpClient;

        // Render's private-service discovery hands us a bare "host:port" (no scheme) — docker-compose's
        // "http://scoring-service:8000" already has one, so only add it when it's missing.
        var baseUrl = options.Value.BaseUrl;
        if (!baseUrl.Contains("://"))
        {
            baseUrl = $"http://{baseUrl}";
        }

        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Add("X-Scoring-Secret", options.Value.SharedSecret);
    }

    public async Task<PredictResponse> PredictAsync(PredictRequest request, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync("/predict", request, JsonOptions, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PredictResponse>(JsonOptions, ct);
        return result ?? throw new InvalidOperationException("Scoring service returned an empty response.");
    }
}
