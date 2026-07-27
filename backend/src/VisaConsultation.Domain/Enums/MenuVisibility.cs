namespace VisaConsultation.Domain.Enums;

[Flags]
public enum MenuVisibility
{
    None = 0,
    Guest = 1,
    Member = 2,
    Admin = 4,
    All = Guest | Member | Admin
}
