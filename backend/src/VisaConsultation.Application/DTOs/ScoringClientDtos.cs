namespace VisaConsultation.Application.DTOs;

// Contract with the Python scoring-service. All configuration (factor points,
// thresholds) is resolved from Postgres by the .NET side first — the scoring
// service is a stateless compute function, not a second source of truth.
public record ScoringFactorInput(string Key, string Label, int Points);

public record ScoringThresholdInput(int MinScore, int MaxScore, string Outcome, string Label);

public record PredictRequest(int MaxScore, List<ScoringFactorInput> Factors, List<ScoringThresholdInput> Thresholds);

public record PredictResponse(int RawScore, int NormalizedScore, string Outcome, string OutcomeLabel, List<ScoringFactorInput> Breakdown);
