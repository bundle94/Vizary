namespace VisaConsultation.Domain.Entities;

/// <summary>
/// Admin-configurable amount for a paid add-on (e.g. key "ONE_ON_ONE_CONSULTATION_FEE").
/// Distinct from PaystackSettings in Infrastructure, which holds the payment gateway's own
/// secret/public API keys — those never appear in this admin-editable table.
/// </summary>
public class Fee
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
