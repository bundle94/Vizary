using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Services;

public class TestimonialService(ITestimonialRepository repository) : ITestimonialService
{
    public async Task<List<TestimonialDto>> GetActiveAsync(CancellationToken ct = default)
    {
        var testimonials = await repository.GetAllAsync(ct);
        return testimonials
            .Where(t => t.IsActive)
            .OrderBy(t => t.DisplayOrder)
            .Select(ToDto)
            .ToList();
    }

    public async Task<List<TestimonialDto>> GetAllForAdminAsync(CancellationToken ct = default)
    {
        var testimonials = await repository.GetAllAsync(ct);
        return testimonials.OrderBy(t => t.DisplayOrder).Select(ToDto).ToList();
    }

    public async Task<TestimonialDto> CreateAsync(UpsertTestimonialRequest request, CancellationToken ct = default)
    {
        var testimonial = new Testimonial
        {
            Id = Guid.NewGuid(),
            AuthorName = request.AuthorName.Trim(),
            Message = request.Message.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(testimonial, ct);
        await repository.SaveChangesAsync(ct);
        return ToDto(testimonial);
    }

    public async Task<TestimonialDto> UpdateAsync(Guid id, UpsertTestimonialRequest request, CancellationToken ct = default)
    {
        var testimonial = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Testimonial not found.");

        testimonial.AuthorName = request.AuthorName.Trim();
        testimonial.Message = request.Message.Trim();
        testimonial.DisplayOrder = request.DisplayOrder;
        testimonial.IsActive = request.IsActive;

        repository.Update(testimonial);
        await repository.SaveChangesAsync(ct);
        return ToDto(testimonial);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var testimonial = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Testimonial not found.");

        repository.Remove(testimonial);
        await repository.SaveChangesAsync(ct);
    }

    private static TestimonialDto ToDto(Testimonial t) => new(t.Id, t.AuthorName, t.Message, t.DisplayOrder, t.IsActive);
}
