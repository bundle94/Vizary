using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IPaymentService
{
    Task<InitializePaymentResponse> InitializeAsync(InitializePaymentApiRequest request, CancellationToken ct = default);
    Task<VerifyPaymentResponse> VerifyAsync(string reference, CancellationToken ct = default);
    Task<List<AdminPaymentDto>> GetSuccessfulPaymentsAsync(CancellationToken ct = default);
    Task<List<PaymentTotalDto>> GetTotalsByCurrencyAsync(CancellationToken ct = default);
}
