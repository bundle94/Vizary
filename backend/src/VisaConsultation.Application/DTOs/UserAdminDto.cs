namespace VisaConsultation.Application.DTOs;

public record UserAdminDto(Guid Id, string Email, string FullName, string Role, bool IsActive, DateTime CreatedAt);
