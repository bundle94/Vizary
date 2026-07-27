using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Domain.Entities;

public class MenuItem
{
    public Guid Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public MenuVisibility VisibleToRoles { get; set; } = MenuVisibility.All;
}
