using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/testimonials")]
[Authorize(Roles = "Admin")]
public class AdminTestimonialsController(ITestimonialService testimonialService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TestimonialDto>>> GetAll(CancellationToken ct) =>
        Ok(await testimonialService.GetAllForAdminAsync(ct));

    [HttpPost]
    public async Task<ActionResult<TestimonialDto>> Create(UpsertTestimonialRequest request, CancellationToken ct) =>
        Ok(await testimonialService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TestimonialDto>> Update(Guid id, UpsertTestimonialRequest request, CancellationToken ct) =>
        Ok(await testimonialService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await testimonialService.DeleteAsync(id, ct);
        return NoContent();
    }
}
