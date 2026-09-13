namespace VisaConsultation.Domain.Entities;

/// <summary>
/// Catalog of registered IPaymentProvider implementations (matched by Name) that the admin can
/// switch between. Exactly one row should be IsActive at a time — enforced by
/// PaymentGatewayService.ActivateAsync, not by a database constraint.
/// </summary>
public class PaymentGateway
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    /// <summary>
    /// False for gateways that are never admin-activated directly (e.g. Stripe, which is routed to
    /// automatically by currency) — PaymentGatewayService.ActivateAsync rejects activating these.
    /// </summary>
    public bool IsSelectable { get; set; } = true;
}
