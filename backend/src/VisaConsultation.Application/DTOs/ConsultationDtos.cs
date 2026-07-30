namespace VisaConsultation.Application.DTOs;

public record ConsultationAnswerRequest(Guid QuestionId, Guid OptionId);

public record SubmitConsultationRequest(Guid OriginCountryId, Guid DestinationCountryId, List<ConsultationAnswerRequest> Answers);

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
    string OriginCountryName,
    string DestinationCountryName,
    DateTime CompletedAt,
    int TotalScore,
    string Outcome);

public record ConsultationHistoryDetailDto(
    Guid SessionId,
    string OriginCountryName,
    string DestinationCountryName,
    DateTime CompletedAt,
    int TotalScore,
    string Outcome,
    List<ScoreBreakdownItemDto> Breakdown);

public record AdminConsultationSummaryDto(
    Guid SessionId,
    string UserEmail,
    string UserFullName,
    string OriginCountryName,
    string DestinationCountryName,
    DateTime CompletedAt,
    int TotalScore,
    string Outcome);

public enum ConsultationStatsGranularity
{
    Month,
    Day,
    Last7Days,
    Year
}

public record ConsultationStatsBucketDto(string Label, int SavedCount, int GuestCount);

public record ConsultationStatsDto(string Granularity, List<ConsultationStatsBucketDto> Buckets);

public record CountryTravelCountDto(string CountryName, int Count);

public record TopCountriesDto(List<CountryTravelCountDto> TopDestinations, List<CountryTravelCountDto> TopOrigins);

public record GuestConsultationCountDto(int Count);
