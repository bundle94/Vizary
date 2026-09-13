using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Services;

public class PaymentGatewayService(IPaymentGatewayRepository repository) : IPaymentGatewayService
{
    public async Task<List<PaymentGatewayDto>> GetAllAsync(CancellationToken ct = default)
    {
        var gateways = await repository.GetAllAsync(ct);
        return gateways.OrderBy(g => g.Name).Select(ToDto).ToList();
    }

    public async Task ActivateAsync(Guid id, CancellationToken ct = default)
    {
        var gateways = await repository.GetAllAsync(ct);
        var target = gateways.FirstOrDefault(g => g.Id == id)
            ?? throw new NotFoundException("Payment gateway not found.");

        if (!target.IsSelectable)
        {
            throw new ValidationAppException("This payment gateway cannot be activated manually.");
        }

        foreach (var gateway in gateways)
        {
            gateway.IsActive = gateway.Id == id;
            repository.Update(gateway);
        }

        await repository.SaveChangesAsync(ct);
    }

    private static PaymentGatewayDto ToDto(PaymentGateway g) => new(g.Id, g.Name, g.IsActive, g.IsSelectable);
}
