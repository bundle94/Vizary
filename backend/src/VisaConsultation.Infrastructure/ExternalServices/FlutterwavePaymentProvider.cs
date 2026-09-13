using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Infrastructure.ExternalServices;

public class FlutterwavePaymentProvider : IPaymentProvider
{
    // Flutterwave's API speaks snake_case JSON (tx_ref, redirect_url, ...).
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public string Name => "Flutterwave";

    private readonly HttpClient _httpClient;
    private readonly string _publicKey;
    private readonly string _redirectUrl;

    public FlutterwavePaymentProvider(HttpClient httpClient, IOptions<FlutterwaveSettings> options)
    {
        _httpClient = httpClient;
        // Unlike Paystack's bare-host BaseUrl, Flutterwave's includes a /v3 path segment — HttpClient
        // only appends relative paths onto that (rather than replacing it) if BaseAddress ends with
        // "/" AND the relative path has no leading "/" (a leading "/" is treated as host-rooted and
        // silently drops the /v3). Both are enforced here and in the two calls below.
        var baseUrl = options.Value.BaseUrl.EndsWith('/') ? options.Value.BaseUrl : options.Value.BaseUrl + "/";
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.Value.SecretKey);
        _publicKey = options.Value.PublicKey;
        _redirectUrl = options.Value.RedirectUrl;
    }

    public async Task<PaymentInitResult> InitializeTransactionAsync(InitializePaymentRequest request, CancellationToken ct = default)
    {
        // Unlike Paystack, Flutterwave takes the amount in normal currency units, not subunits.
        var payload = new
        {
            tx_ref = request.Reference,
            amount = request.Amount,
            currency = request.Currency,
            redirect_url = _redirectUrl,
            customer = new { email = request.Email }
        };

        var response = await _httpClient.PostAsJsonAsync("payments", payload, JsonOptions, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<FlutterwaveInitializeResponse>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Flutterwave returned an empty initialize response.");

        if (!string.Equals(result.Status, "success", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Flutterwave rejected the transaction: {result.Message}");
        }

        // Flutterwave has no access-code/resume-popup equivalent — its "Standard" flow is a
        // hosted checkout page (the link below), not an inline-JS-with-server-locked-amount flow
        // like Paystack's. A future frontend integration for Flutterwave would redirect here
        // (or embed it) rather than reusing the Paystack popup code path.
        return new PaymentInitResult(request.Reference, string.Empty, result.Data.Link, _publicKey);
    }

    public async Task<PaymentVerificationResult> VerifyTransactionAsync(string reference, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"transactions/verify_by_reference?tx_ref={Uri.EscapeDataString(reference)}", ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<FlutterwaveVerifyResponse>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Flutterwave returned an empty verify response.");

        // Flutterwave uses "successful" where Paystack uses "success" — this is exactly the kind
        // of provider-specific vocabulary PaymentService should never need to know about.
        var success = string.Equals(result.Status, "success", StringComparison.OrdinalIgnoreCase)
            && string.Equals(result.Data.Status, "successful", StringComparison.OrdinalIgnoreCase);

        return new PaymentVerificationResult(success, result.Data.Status, result.Data.Amount, result.Data.Currency);
    }

    private record FlutterwaveInitializeResponse(string Status, string Message, FlutterwaveInitializeData Data);
    private record FlutterwaveInitializeData(string Link);

    private record FlutterwaveVerifyResponse(string Status, string Message, FlutterwaveVerifyData Data);
    private record FlutterwaveVerifyData(string Status, decimal Amount, string Currency, string TxRef);
}
