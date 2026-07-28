using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/testimonials")]
[AllowAnonymous]
public class TestimonialsController(ITestimonialService testimonialService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TestimonialDto>>> GetActive(CancellationToken ct) =>
        Ok(await testimonialService.GetActiveAsync(ct));
}
