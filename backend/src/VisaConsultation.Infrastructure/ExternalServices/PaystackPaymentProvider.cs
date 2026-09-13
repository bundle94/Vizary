using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Infrastructure.ExternalServices;

public class PaystackPaymentProvider : IPaymentProvider
{
    // Paystack's API speaks snake_case JSON (authorization_url, access_code, ...).
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public string Name => "Paystack";

    private readonly HttpClient _httpClient;
    private readonly string _publicKey;

    public PaystackPaymentProvider(HttpClient httpClient, IOptions<PaystackSettings> options)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(options.Value.BaseUrl);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.Value.SecretKey);
        _publicKey = options.Value.PublicKey;
    }

    public async Task<PaymentInitResult> InitializeTransactionAsync(InitializePaymentRequest request, CancellationToken ct = default)
    {
        // Paystack expects the amount in the smallest currency unit (kobo/cents).
        var amountInSubunits = (long)Math.Round(request.Amount * 100, MidpointRounding.AwayFromZero);

        var payload = new
        {
            email = request.Email,
            amount = amountInSubunits,
            currency = request.Currency,
            reference = request.Reference
        };

        var response = await _httpClient.PostAsJsonAsync("/transaction/initialize", payload, JsonOptions, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PaystackInitializeResponse>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Paystack returned an empty initialize response.");

        if (!result.Status)
        {
            throw new InvalidOperationException($"Paystack rejected the transaction: {result.Message}");
        }

        return new PaymentInitResult(result.Data.Reference, result.Data.AccessCode, result.Data.AuthorizationUrl, _publicKey);
    }

    public async Task<PaymentVerificationResult> VerifyTransactionAsync(string reference, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"/transaction/verify/{Uri.EscapeDataString(reference)}", ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PaystackVerifyResponse>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Paystack returned an empty verify response.");

        var success = result.Status && string.Equals(result.Data.Status, "success", StringComparison.OrdinalIgnoreCase);
        // Paystack reports amount in kobo/cents — convert back to the real decimal amount here so
        // PaymentService never has to know any provider's subunit convention.
        return new PaymentVerificationResult(success, result.Data.Status, result.Data.Amount / 100m, result.Data.Currency);
    }

    private record PaystackInitializeResponse(bool Status, string Message, PaystackInitializeData Data);
    private record PaystackInitializeData(string AuthorizationUrl, string AccessCode, string Reference);

    private record PaystackVerifyResponse(bool Status, string Message, PaystackVerifyData Data);
    private record PaystackVerifyData(string Status, long Amount, string Currency, string Reference);
}
