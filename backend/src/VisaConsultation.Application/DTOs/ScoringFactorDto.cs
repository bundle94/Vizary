namespace VisaConsultation.Application.DTOs;

public record ScoringFactorDto(Guid Id, string Key, string Description, int PointsImpact, bool IsActive);

public record UpdateScoringFactorRequest(string Description, int PointsImpact, bool IsActive);
