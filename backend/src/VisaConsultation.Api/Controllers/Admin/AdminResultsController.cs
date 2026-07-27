using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/results")]
[Authorize(Roles = "Admin")]
public class AdminResultsController(IConsultationService consultationService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminConsultationSummaryDto>>> GetAll(CancellationToken ct) =>
        Ok(await consultationService.GetAllForAdminAsync(ct));
}
