using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Domain.Entities;

/// <summary>
/// Server-side record of a payment attempt. Created as Pending at initialize time with the
/// amount/currency copied from the Fee at that moment — never re-trusted from the client — and
/// transitioned to Success/Failed only once the provider's transaction is verified server-side.
/// The Calendly booking URL is only ever handed out for a Reference whose Status is Success.
/// </summary>
public class PaymentTransaction
{
    public Guid Id { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string FeeKey { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Provider { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
}
