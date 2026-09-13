using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class PaymentGatewayRepository(AppDbContext context) : Repository<PaymentGateway>(context), IPaymentGatewayRepository
{
    public Task<PaymentGateway?> GetActiveAsync(CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(g => g.IsActive, ct);
}
