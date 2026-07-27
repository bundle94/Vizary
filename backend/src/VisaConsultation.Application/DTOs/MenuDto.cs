namespace VisaConsultation.Application.DTOs;

public record MenuItemDto(Guid Id, string Label, string Path, string Icon, int DisplayOrder, bool IsActive, string VisibleToRoles);

public record UpsertMenuItemRequest(string Label, string Path, string Icon, int DisplayOrder, bool IsActive, string VisibleToRoles);
