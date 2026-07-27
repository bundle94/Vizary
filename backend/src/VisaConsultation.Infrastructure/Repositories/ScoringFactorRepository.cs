using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class ScoringFactorRepository(AppDbContext context) : Repository<ScoringFactor>(context), IScoringFactorRepository
{
    public Task<ScoringFactor?> GetByKeyAsync(string key, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(f => f.Key == key, ct);
}
