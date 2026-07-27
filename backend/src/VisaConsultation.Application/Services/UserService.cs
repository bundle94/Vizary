using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Application.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<List<UserAdminDto>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await userRepository.GetAllAsync(ct);
        return users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserAdminDto(u.Id, u.Email, u.FullName, u.Role.ToString(), u.IsActive, u.CreatedAt))
            .ToList();
    }

    public async Task SetActiveAsync(Guid userId, bool isActive, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException("User not found.");

        user.IsActive = isActive;
        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);
    }
}
