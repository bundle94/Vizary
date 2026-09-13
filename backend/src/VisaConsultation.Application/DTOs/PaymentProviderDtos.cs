namespace VisaConsultation.Application.DTOs;

// Contract with IPaymentProvider (Paystack today). Amount/Currency are always resolved
// server-side from the Fees table before this request is built — never a client-supplied amount.
public record InitializePaymentRequest(string Email, string Reference, decimal Amount, string Currency);

public record PaymentInitResult(string Reference, string AccessCode, string AuthorizationUrl, string PublicKey);

// Amount is always the real decimal amount (e.g. 100.00), never a provider-specific subunit
// representation (Paystack's kobo, etc.) — each IPaymentProvider converts its own native format
// into this before returning, so PaymentService never needs to know provider-specific quirks.
public record PaymentVerificationResult(bool Success, string Status, decimal Amount, string Currency);

// Contract with ISchedulingProvider (Calendly today).
public record SchedulingPrefill(string Name, string Email);

// What a scheduling provider reports back about an already-booked slot. StartTime is always UTC.
// InviteeName/InviteeEmail are the platform's own record of who booked, which can differ from the
// values we prefilled if the customer edited them on the booking page.
public record ScheduledEventDetails(
    string EventTypeName,
    DateTime StartTime,
    string HostName,
    string? InviteeName,
    string? InviteeEmail);
