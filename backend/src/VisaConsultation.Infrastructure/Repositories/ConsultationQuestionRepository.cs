using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class ConsultationQuestionRepository(AppDbContext context)
    : Repository<ConsultationQuestion>(context), IConsultationQuestionRepository
{
    public async Task<List<ConsultationQuestion>> GetActiveWithOptionsAsync(CancellationToken ct = default) =>
        await Set.Include(q => q.Options).Where(q => q.IsActive).ToListAsync(ct);

    public async Task<List<ConsultationQuestion>> GetAllWithOptionsAsync(CancellationToken ct = default) =>
        await Set.Include(q => q.Options).ToListAsync(ct);

    public async Task<ConsultationQuestion?> GetByIdWithOptionsAsync(Guid id, CancellationToken ct = default) =>
        await Set.Include(q => q.Options).FirstOrDefaultAsync(q => q.Id == id, ct);

    public async Task<List<QuestionOption>> GetOptionsByIdsAsync(IEnumerable<Guid> optionIds, CancellationToken ct = default) =>
        await Context.Set<QuestionOption>()
            .Include(o => o.Question)
            .Where(o => optionIds.Contains(o.Id))
            .ToListAsync(ct);
}
