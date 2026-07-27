using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class MenuService(IMenuItemRepository repository) : IMenuService
{
    public async Task<List<MenuItemDto>> GetForRoleAsync(string? role, CancellationToken ct = default)
    {
        var visibility = role switch
        {
            "Admin" => MenuVisibility.Admin,
            "Member" => MenuVisibility.Member,
            _ => MenuVisibility.Guest
        };

        var items = await repository.GetAllAsync(ct);
        return items
            .Where(i => i.IsActive && i.VisibleToRoles.HasFlag(visibility))
            .OrderBy(i => i.DisplayOrder)
            .Select(ToDto)
            .ToList();
    }

    public async Task<List<MenuItemDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await repository.GetAllAsync(ct);
        return items.OrderBy(i => i.DisplayOrder).Select(ToDto).ToList();
    }

    public async Task<MenuItemDto> CreateAsync(UpsertMenuItemRequest request, CancellationToken ct = default)
    {
        var item = new MenuItem
        {
            Id = Guid.NewGuid(),
            Label = request.Label.Trim(),
            Path = request.Path.Trim(),
            Icon = request.Icon.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            VisibleToRoles = ParseVisibility(request.VisibleToRoles)
        };

        await repository.AddAsync(item, ct);
        await repository.SaveChangesAsync(ct);
        return ToDto(item);
    }

    public async Task<MenuItemDto> UpdateAsync(Guid id, UpsertMenuItemRequest request, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Menu item not found.");

        item.Label = request.Label.Trim();
        item.Path = request.Path.Trim();
        item.Icon = request.Icon.Trim();
        item.DisplayOrder = request.DisplayOrder;
        item.IsActive = request.IsActive;
        item.VisibleToRoles = ParseVisibility(request.VisibleToRoles);

        repository.Update(item);
        await repository.SaveChangesAsync(ct);
        return ToDto(item);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var item = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Menu item not found.");

        repository.Remove(item);
        await repository.SaveChangesAsync(ct);
    }

    private static MenuVisibility ParseVisibility(string value)
    {
        // Accept comma-separated combinations, e.g. "Guest,Member".
        var parts = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var result = MenuVisibility.None;
        foreach (var part in parts)
        {
            if (!Enum.TryParse<MenuVisibility>(part, true, out var parsed))
            {
                throw new ValidationAppException($"Unknown visibility '{part}'.");
            }
            result |= parsed;
        }

        if (result == MenuVisibility.None)
        {
            throw new ValidationAppException("VisibleToRoles must include at least one role.");
        }

        return result;
    }

    private static MenuItemDto ToDto(MenuItem m) => new(m.Id, m.Label, m.Path, m.Icon, m.DisplayOrder, m.IsActive, m.VisibleToRoles.ToString());
}
