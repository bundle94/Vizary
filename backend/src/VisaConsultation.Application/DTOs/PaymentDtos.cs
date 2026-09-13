namespace VisaConsultation.Application.DTOs;

public record InitializePaymentApiRequest(string FeeKey, string Email, string FullName);

public record InitializePaymentResponse(
    string Reference, string AccessCode, string AuthorizationUrl, string PublicKey, decimal Amount, string Currency);

public record VerifyPaymentRequest(string Reference);

public record VerifyPaymentResponse(bool Verified, string Status);

public record BookingUrlResponse(string Url);
