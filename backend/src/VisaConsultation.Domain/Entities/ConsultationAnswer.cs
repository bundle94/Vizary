namespace VisaConsultation.Domain.Entities;

public class ConsultationAnswer
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public ConsultationSession? Session { get; set; }
    public Guid QuestionId { get; set; }
    public ConsultationQuestion? Question { get; set; }
    public Guid OptionId { get; set; }
    public QuestionOption? Option { get; set; }
    public int ScoreAwarded { get; set; }
}
