using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class ConsultationSubmissionLogRepository(AppDbContext context)
    : Repository<ConsultationSubmissionLog>(context), IConsultationSubmissionLogRepository
{
    public async Task<List<ConsultationSubmissionLog>> GetAllWithCountriesAsync(CancellationToken ct = default) =>
        await Set.Include(l => l.OriginCountry).Include(l => l.DestinationCountry).ToListAsync(ct);

    public async Task<int> CountGuestAsync(CancellationToken ct = default) =>
        await Set.CountAsync(l => l.IsGuest, ct);
}
