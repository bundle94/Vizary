using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class BookingService(
    IPaymentTransactionRepository transactionRepository,
    IBookedConsultationRepository consultationRepository,
    ISchedulingPlatformRepository schedulingPlatformRepository,
    IEnumerable<ISchedulingProvider> schedulingProviders) : IBookingService
{
    public async Task<string> GetSchedulingUrlAsync(string fullName, string email, CancellationToken ct = default)
    {
        var (name, normalizedEmail) = NormalizeContact(fullName, email);
        var provider = await ResolveProviderAsync(ct);
        return await provider.GetBookingUrlAsync(new SchedulingPrefill(name, normalizedEmail), ct);
    }

    public async Task<ScheduleConsultationResponse> ScheduleAsync(ScheduleConsultationRequest request, CancellationToken ct = default)
    {
        var (name, email) = NormalizeContact(request.FullName, request.Email);

        if (string.IsNullOrWhiteSpace(request.EventUri))
        {
            throw new ValidationAppException("The booked slot could not be identified.");
        }

        // The same browser message can arrive twice (re-render, double-post); the platform's event
        // URI is unique per booked slot, so reuse the existing row rather than duplicating it.
        var existing = await consultationRepository.GetBySchedulingEventUriAsync(request.EventUri, ct);
        if (existing is not null)
        {
            return new ScheduleConsultationResponse(existing.Id);
        }

        var provider = await ResolveProviderAsync(ct);
        var details = await provider.GetScheduledEventAsync(request.EventUri, request.InviteeUri, ct);

        var consultation = new BookedConsultation
        {
            Id = Guid.NewGuid(),
            // Prefer the platform's own record of the invitee — the customer may have edited the
            // prefilled values on the booking page.
            InviteeName = string.IsNullOrWhiteSpace(details.InviteeName) ? name : details.InviteeName!,
            InviteeEmail = string.IsNullOrWhiteSpace(details.InviteeEmail) ? email : details.InviteeEmail!.Trim().ToLowerInvariant(),
            ConsultationType = details.EventTypeName,
            ScheduledAt = details.StartTime,
            HostName = details.HostName,
            SchedulingEventUri = request.EventUri,
            Status = ConsultationStatus.PendingPayment,
            CreatedAt = DateTime.UtcNow
        };

        await consultationRepository.AddAsync(consultation, ct);
        await consultationRepository.SaveChangesAsync(ct);

        return new ScheduleConsultationResponse(consultation.Id);
    }

    public async Task ConfirmAsync(ConfirmConsultationRequest request, CancellationToken ct = default)
    {
        var consultation = await consultationRepository.GetByIdAsync(request.ConsultationId, ct)
            ?? throw new NotFoundException("Consultation not found.");

        if (consultation.Status == ConsultationStatus.Confirmed)
        {
            return;
        }

        // Whether the fee was actually paid is decided here from our own verified payment record —
        // never from the caller claiming it was.
        var transaction = await transactionRepository.GetByReferenceAsync(request.Reference, ct);
        if (transaction is null || transaction.Status != PaymentStatus.Success)
        {
            throw new UnauthorizedAppException("This payment has not been verified.");
        }

        consultation.Status = ConsultationStatus.Confirmed;
        consultation.PaymentReference = transaction.Reference;
        consultation.ConfirmedAt = DateTime.UtcNow;
        consultationRepository.Update(consultation);
        await consultationRepository.SaveChangesAsync(ct);
    }

    public async Task<List<AdminConsultationDto>> GetConfirmedConsultationsAsync(CancellationToken ct = default)
    {
        var consultations = await consultationRepository.FindAsync(c => c.Status == ConsultationStatus.Confirmed, ct);
        return consultations
            .OrderByDescending(c => c.ScheduledAt)
            .Select(c => new AdminConsultationDto(
                c.InviteeName, c.InviteeEmail, c.ConsultationType, c.ScheduledAt, c.HostName, c.PaymentReference ?? string.Empty))
            .ToList();
    }

    private static (string Name, string Email) NormalizeContact(string fullName, string email)
    {
        var name = (fullName ?? string.Empty).Trim();
        var normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(normalizedEmail))
        {
            throw new ValidationAppException("Name and email are required.");
        }

        return (name, normalizedEmail);
    }

    private async Task<ISchedulingProvider> ResolveProviderAsync(CancellationToken ct)
    {
        var platform = await schedulingPlatformRepository.GetActiveAsync(ct)
            ?? throw new NotFoundException("No active scheduling platform is configured.");

        return schedulingProviders.FirstOrDefault(p => p.Name == platform.Name)
            ?? throw new NotFoundException("No active scheduling platform is configured.");
    }
}
