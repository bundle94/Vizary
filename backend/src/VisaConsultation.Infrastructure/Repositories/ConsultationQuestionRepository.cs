using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class ConsultationQuestionRepository(AppDbContext context)
    : Repository<ConsultationQuestion>(context), IConsultationQuestionRepository
{
    public async Task<List<ConsultationQuestion>> GetActiveWithOptionsAsync(CancellationToken ct = default) =>
        await Set.Include(q => q.Options).Include(q => q.Countries).Where(q => q.IsActive).ToListAsync(ct);

    public async Task<List<ConsultationQuestion>> GetActiveWithOptionsForCountryAsync(Guid countryId, CancellationToken ct = default) =>
        await Set.Include(q => q.Options)
            .Include(q => q.Countries)
            .Where(q => q.IsActive && (q.IsGeneral || q.Countries.Any(c => c.Id == countryId)))
            .ToListAsync(ct);

    public async Task<List<ConsultationQuestion>> GetAllWithOptionsAsync(CancellationToken ct = default) =>
        await Set.Include(q => q.Options).Include(q => q.Countries).ToListAsync(ct);

    public async Task<ConsultationQuestion?> GetByIdWithOptionsAsync(Guid id, CancellationToken ct = default) =>
        await Set.Include(q => q.Options).Include(q => q.Countries).FirstOrDefaultAsync(q => q.Id == id, ct);
}
