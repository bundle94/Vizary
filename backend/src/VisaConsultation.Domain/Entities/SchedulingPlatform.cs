namespace VisaConsultation.Domain.Entities;

/// <summary>
/// Catalog of registered ISchedulingProvider implementations (matched by Name) that the admin
/// can switch between. Exactly one row should be IsActive at a time — enforced by
/// SchedulingPlatformService.ActivateAsync, not by a database constraint.
/// </summary>
public class SchedulingPlatform
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
