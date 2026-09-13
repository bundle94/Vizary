namespace VisaConsultation.Application.Interfaces;

public interface IBookingService
{
    Task<string> GetSchedulingUrlAsync(string reference, CancellationToken ct = default);
}
