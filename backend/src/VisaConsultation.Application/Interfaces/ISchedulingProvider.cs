using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

/// <summary>
/// Produces a bookable scheduling URL for a confirmed payment. Kept separate from
/// IBookingService so the scheduling vendor (Calendly today) is swappable without touching
/// business logic — mirrors IScoringClient/IPaymentProvider.
/// </summary>
public interface ISchedulingProvider
{
    /// <summary>Matched against SchedulingPlatform.Name to resolve which registered provider is active.</summary>
    string Name { get; }

    Task<string> GetBookingUrlAsync(SchedulingPrefill prefill, CancellationToken ct = default);

    /// <summary>
    /// Looks up a slot the customer has already booked. eventUri/inviteeUri come from the browser,
    /// so implementations must validate they actually belong to the provider before calling out.
    /// </summary>
    Task<ScheduledEventDetails> GetScheduledEventAsync(string eventUri, string? inviteeUri, CancellationToken ct = default);
}
