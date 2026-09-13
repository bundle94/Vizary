using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/scheduling-platforms")]
[Authorize(Roles = "Admin")]
public class AdminSchedulingPlatformsController(ISchedulingPlatformService schedulingPlatformService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SchedulingPlatformDto>>> GetAll(CancellationToken ct) =>
        Ok(await schedulingPlatformService.GetAllAsync(ct));

    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await schedulingPlatformService.ActivateAsync(id, ct);
        return NoContent();
    }
}
