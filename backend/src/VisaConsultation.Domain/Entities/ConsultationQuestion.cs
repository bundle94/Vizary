namespace VisaConsultation.Domain.Entities;

public class ConsultationQuestion
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>True = shown to every applicant. False = shown only to applicants for one of <see cref="Countries"/>.</summary>
    public bool IsGeneral { get; set; } = true;

    public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
    public ICollection<Country> Countries { get; set; } = new List<Country>();
}
