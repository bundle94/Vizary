using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class SchedulingPlatformRepository(AppDbContext context) : Repository<SchedulingPlatform>(context), ISchedulingPlatformRepository
{
    public Task<SchedulingPlatform?> GetActiveAsync(CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(p => p.IsActive, ct);
}
