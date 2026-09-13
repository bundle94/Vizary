using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class FeeRepository(AppDbContext context) : Repository<Fee>(context), IFeeRepository
{
    public Task<Fee?> GetByKeyAsync(string key, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(f => f.Key == key, ct);
}
