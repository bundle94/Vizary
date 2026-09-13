using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Infrastructure.ExternalServices;

// Stripe is only ever routed to for USD/EUR/GBP (see PaymentService's currency-based resolution) —
// it is never chosen via the admin-switchable PaymentGateway.IsActive mechanism the way
// Paystack/Flutterwave are.
public class StripePaymentProvider : IPaymentProvider
{
    // Stripe's REST API speaks snake_case JSON (payment_status, amount_total, ...).
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    public string Name => "Stripe";

    private readonly HttpClient _httpClient;
    private readonly string _publicKey;
    private readonly string _successUrl;
    private readonly string _cancelUrl;

    public StripePaymentProvider(HttpClient httpClient, IOptions<StripeSettings> options)
    {
        _httpClient = httpClient;
        // Same BaseAddress-plus-path-segment gotcha as Flutterwave's /v3 — BaseUrl ends in /v1, so it
        // must end with "/" and relative paths below must have no leading "/".
        var baseUrl = options.Value.BaseUrl.EndsWith('/') ? options.Value.BaseUrl : options.Value.BaseUrl + "/";
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.Value.SecretKey);
        _publicKey = options.Value.PublicKey;
        _successUrl = options.Value.SuccessUrl;
        _cancelUrl = options.Value.CancelUrl;
    }

    public async Task<PaymentInitResult> InitializeTransactionAsync(InitializePaymentRequest request, CancellationToken ct = default)
    {
        // Stripe's REST API takes application/x-www-form-urlencoded bodies, not JSON — including for
        // nested params like line item price data, expressed via bracketed keys.
        var amountInSubunits = (long)Math.Round(request.Amount * 100, MidpointRounding.AwayFromZero);
        var form = new List<KeyValuePair<string, string>>
        {
            new("mode", "payment"),
            new("success_url", _successUrl),
            new("cancel_url", _cancelUrl),
            new("customer_email", request.Email),
            new("client_reference_id", request.Reference),
            new("line_items[0][quantity]", "1"),
            new("line_items[0][price_data][currency]", request.Currency.ToLowerInvariant()),
            new("line_items[0][price_data][unit_amount]", amountInSubunits.ToString()),
            new("line_items[0][price_data][product_data][name]", "Consultation Fee")
        };

        var response = await _httpClient.PostAsync("checkout/sessions", new FormUrlEncodedContent(form), ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<StripeCheckoutSession>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Stripe returned an empty checkout session response.");

        // Unlike Paystack/Flutterwave, Stripe doesn't let a client-supplied reference double as its
        // own primary key — the session's own id becomes our canonical reference, and verification
        // below looks sessions up by it.
        return new PaymentInitResult(result.Id, string.Empty, result.Url, _publicKey);
    }

    public async Task<PaymentVerificationResult> VerifyTransactionAsync(string reference, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync($"checkout/sessions/{Uri.EscapeDataString(reference)}", ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<StripeCheckoutSession>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Stripe returned an empty checkout session response.");

        // "paid" is Stripe's definitive "money has moved" signal — more reliable than the session's
        // own open/complete/expired lifecycle status.
        var success = string.Equals(result.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase);
        var amount = (result.AmountTotal ?? 0) / 100m;
        var currency = (result.Currency ?? string.Empty).ToUpperInvariant();

        return new PaymentVerificationResult(success, result.PaymentStatus ?? "unknown", amount, currency);
    }

    private record StripeCheckoutSession(string Id, string Url, string? PaymentStatus, string? Status, long? AmountTotal, string? Currency);
}
