namespace VisaConsultation.Application.DTOs;

// Public-facing shapes deliberately omit ScoreValue so the quiz can't be gamed.
public record QuestionOptionDto(Guid Id, string Label, int DisplayOrder);

public record QuestionDto(Guid Id, string Text, int DisplayOrder, List<QuestionOptionDto> Options);

// Admin-facing shapes expose the configurable scores and country scoping.
public record AdminQuestionOptionDto(Guid Id, string Label, int ScoreValue, int DisplayOrder);

public record AdminQuestionDto(
    Guid Id,
    string Text,
    int DisplayOrder,
    bool IsActive,
    bool IsGeneral,
    List<Guid> CountryIds,
    List<AdminQuestionOptionDto> Options);

public record UpsertQuestionOptionRequest(Guid? Id, string Label, int ScoreValue, int DisplayOrder);

public record UpsertQuestionRequest(
    string Text,
    int DisplayOrder,
    bool IsActive,
    bool IsGeneral,
    List<Guid> CountryIds,
    List<UpsertQuestionOptionRequest> Options);

public record QuestionMaxScoreDto(Guid QuestionId, string Text, int MaxOptionScore, bool IsGeneral);

public record CountryScoreSummaryDto(Guid CountryId, string CountryName, int CountrySpecificMaxScore, int TotalMaxScore, bool IsBalanced);

public record QuestionScoreSummaryDto(
    int GeneralMaxScore,
    bool GeneralIsBalanced,
    List<QuestionMaxScoreDto> PerQuestion,
    List<CountryScoreSummaryDto> PerCountry);
