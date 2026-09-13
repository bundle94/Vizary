using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class PaymentTransactionRepository(AppDbContext context) : Repository<PaymentTransaction>(context), IPaymentTransactionRepository
{
    public Task<PaymentTransaction?> GetByReferenceAsync(string reference, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(p => p.Reference == reference, ct);
}
