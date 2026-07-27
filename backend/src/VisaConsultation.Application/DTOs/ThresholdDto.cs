namespace VisaConsultation.Application.DTOs;

public record ThresholdDto(Guid Id, int MinScore, int MaxScore, string Outcome, string Label);

public record UpsertThresholdRequest(int MinScore, int MaxScore, string Outcome, string Label);
