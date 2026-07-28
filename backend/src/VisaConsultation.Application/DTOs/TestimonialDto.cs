namespace VisaConsultation.Application.DTOs;

public record TestimonialDto(Guid Id, string AuthorName, string Message, int DisplayOrder, bool IsActive);

public record UpsertTestimonialRequest(string AuthorName, string Message, int DisplayOrder, bool IsActive);
