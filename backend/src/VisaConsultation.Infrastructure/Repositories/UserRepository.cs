using Microsoft.EntityFrameworkCore;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : Repository<User>(context), IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(u => u.Email == email, ct);
}
