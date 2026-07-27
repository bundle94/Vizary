using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IMenuService
{
    /// <param name="role">null for guest (unauthenticated), otherwise "Member" or "Admin".</param>
    Task<List<MenuItemDto>> GetForRoleAsync(string? role, CancellationToken ct = default);
    Task<List<MenuItemDto>> GetAllAsync(CancellationToken ct = default);
    Task<MenuItemDto> CreateAsync(UpsertMenuItemRequest request, CancellationToken ct = default);
    Task<MenuItemDto> UpdateAsync(Guid id, UpsertMenuItemRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
