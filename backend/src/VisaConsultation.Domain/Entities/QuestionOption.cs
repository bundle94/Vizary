namespace VisaConsultation.Domain.Entities;

public class QuestionOption
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public ConsultationQuestion? Question { get; set; }
    public string Label { get; set; } = string.Empty;
    public int ScoreValue { get; set; }
    public int DisplayOrder { get; set; }
}
