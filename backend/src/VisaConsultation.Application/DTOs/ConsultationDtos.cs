namespace VisaConsultation.Application.DTOs;

public record ConsultationAnswerRequest(Guid QuestionId, Guid OptionId);

public record SubmitConsultationRequest(Guid CountryId, List<ConsultationAnswerRequest> Answers);

public record ScoreBreakdownItemDto(string Label, int Points);

public record ConsultationResultDto(
    Guid? SessionId,
    int TotalScore,
    string Outcome,
    string OutcomeLabel,
    List<ScoreBreakdownItemDto> Breakdown,
    bool Persisted);

public record ConsultationHistoryItemDto(
    Guid SessionId,
    string CountryName,
    DateTime CompletedAt,
    int TotalScore,
    string Outcome);

public record ConsultationHistoryDetailDto(
    Guid SessionId,
    string CountryName,
    DateTime CompletedAt,
    int TotalScore,
    string Outcome,
    List<ScoreBreakdownItemDto> Breakdown);

public record AdminConsultationSummaryDto(
    Guid SessionId,
    string UserEmail,
    string UserFullName,
    string CountryName,
    DateTime CompletedAt,
    int TotalScore,
    string Outcome);
