using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class BookingService(
    IPaymentTransactionRepository transactionRepository,
    ISchedulingPlatformRepository schedulingPlatformRepository,
    IEnumerable<ISchedulingProvider> schedulingProviders) : IBookingService
{
    public async Task<string> GetSchedulingUrlAsync(string reference, CancellationToken ct = default)
    {
        var transaction = await transactionRepository.GetByReferenceAsync(reference, ct);
        if (transaction is null || transaction.Status != PaymentStatus.Success)
        {
            throw new UnauthorizedAppException("This payment has not been verified.");
        }

        var platform = await schedulingPlatformRepository.GetActiveAsync(ct)
            ?? throw new NotFoundException("No active scheduling platform is configured.");

        var provider = schedulingProviders.FirstOrDefault(p => p.Name == platform.Name)
            ?? throw new NotFoundException("No active scheduling platform is configured.");

        // Prefill comes from our own verified record, never from the request — closes any
        // tampering surface on this endpoint even if the frontend's step-gating is bypassed.
        return await provider.GetBookingUrlAsync(new SchedulingPrefill(transaction.FullName, transaction.Email), ct);
    }
}
