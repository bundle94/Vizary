using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class ConsultationSessionRepository(AppDbContext context)
    : Repository<ConsultationSession>(context), IConsultationSessionRepository
{
    private IQueryable<ConsultationSession> WithDetails() => Set
        .Include(s => s.OriginCountry)
        .Include(s => s.DestinationCountry)
        .Include(s => s.User)
        .Include(s => s.Answers).ThenInclude(a => a.Question)
        .Include(s => s.Answers).ThenInclude(a => a.Option);

    public async Task<List<ConsultationSession>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await Set.Include(s => s.OriginCountry).Include(s => s.DestinationCountry).Where(s => s.UserId == userId).ToListAsync(ct);

    public async Task<ConsultationSession?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await WithDetails().FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<List<ConsultationSession>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        await Set.Include(s => s.OriginCountry).Include(s => s.DestinationCountry).Include(s => s.User).ToListAsync(ct);
}
