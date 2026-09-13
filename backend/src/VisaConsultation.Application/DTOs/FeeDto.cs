namespace VisaConsultation.Application.DTOs;

// Public shape — just enough for the booking modal to display/charge the fee.
public record PublicFeeDto(string Key, decimal Amount, string Currency);

// Admin-facing shape.
public record FeeDto(Guid Id, string Key, decimal Amount, string Currency, bool IsActive);

public record UpsertFeeRequest(string Key, decimal Amount, string Currency, bool IsActive);
