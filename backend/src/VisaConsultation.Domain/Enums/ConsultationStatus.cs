namespace VisaConsultation.Domain.Enums;

public enum ConsultationStatus
{
    /// <summary>Slot is booked on the scheduling platform but the fee has not been paid yet.</summary>
    PendingPayment = 0,

    /// <summary>Booked and paid for — only these appear on the admin Consultations page.</summary>
    Confirmed = 1
}
