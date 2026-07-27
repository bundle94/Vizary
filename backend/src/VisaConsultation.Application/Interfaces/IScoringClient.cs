using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

/// <summary>
/// Talks to the Python scoring-service. Kept separate from IConsultationService so the
/// HTTP-calling concern is swappable (e.g. for a future real ML model) without touching
/// business logic.
/// </summary>
public interface IScoringClient
{
    Task<PredictResponse> PredictAsync(PredictRequest request, CancellationToken ct = default);
}
