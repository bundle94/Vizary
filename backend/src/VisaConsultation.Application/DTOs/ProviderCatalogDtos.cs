namespace VisaConsultation.Application.DTOs;

public record PaymentGatewayDto(Guid Id, string Name, bool IsActive, bool IsSelectable);

public record SchedulingPlatformDto(Guid Id, string Name, bool IsActive);

public record AdminPaymentDto(string Reference, string FeeKey, string FullName, string Email, decimal Amount, string Currency, DateTime PaidAt, string Gateway);

public record PaymentTotalDto(string Currency, decimal TotalAmount);
