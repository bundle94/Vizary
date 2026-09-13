using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class BookedConsultationRepository(AppDbContext context)
    : Repository<BookedConsultation>(context), IBookedConsultationRepository
{
    public Task<BookedConsultation?> GetBySchedulingEventUriAsync(string eventUri, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(c => c.SchedulingEventUri == eventUri, ct);
}
