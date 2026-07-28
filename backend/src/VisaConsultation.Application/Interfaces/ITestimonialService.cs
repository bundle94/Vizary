using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface ITestimonialService
{
    Task<List<TestimonialDto>> GetActiveAsync(CancellationToken ct = default);
    Task<List<TestimonialDto>> GetAllForAdminAsync(CancellationToken ct = default);
    Task<TestimonialDto> CreateAsync(UpsertTestimonialRequest request, CancellationToken ct = default);
    Task<TestimonialDto> UpdateAsync(Guid id, UpsertTestimonialRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
