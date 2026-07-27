using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IUserService
{
    Task<List<UserAdminDto>> GetAllAsync(CancellationToken ct = default);
    Task SetActiveAsync(Guid userId, bool isActive, CancellationToken ct = default);
}
