using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class RuleRepository(AppDbContext context) : Repository<Rule>(context), IRuleRepository
{
    public async Task<List<Rule>> GetActiveWithCountriesAsync(CancellationToken ct = default) =>
        await Set.Include(r => r.ToCountry).Include(r => r.FromCountries).Where(r => r.IsActive).ToListAsync(ct);

    public async Task<List<Rule>> GetAllWithCountriesAsync(CancellationToken ct = default) =>
        await Set.Include(r => r.ToCountry).Include(r => r.FromCountries).ToListAsync(ct);

    public async Task<Rule?> GetByIdWithCountriesAsync(Guid id, CancellationToken ct = default) =>
        await Set.Include(r => r.ToCountry).Include(r => r.FromCountries).FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<Rule?> FindMatchingActiveRuleAsync(Guid originCountryId, Guid destinationCountryId, CancellationToken ct = default) =>
        await Set
            .Include(r => r.FromCountries)
            .Where(r => r.IsActive && r.ToCountryId == destinationCountryId && r.FromCountries.Any(c => c.Id == originCountryId))
            .FirstOrDefaultAsync(ct);
}
