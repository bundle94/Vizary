using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IPaymentGatewayService
{
    Task<List<PaymentGatewayDto>> GetAllAsync(CancellationToken ct = default);
    Task ActivateAsync(Guid id, CancellationToken ct = default);
}
