using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/thresholds")]
[Authorize(Roles = "Admin")]
public class AdminThresholdsController(IThresholdService thresholdService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ThresholdDto>>> GetAll(CancellationToken ct) =>
        Ok(await thresholdService.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<ThresholdDto>> Create(UpsertThresholdRequest request, CancellationToken ct) =>
        Ok(await thresholdService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ThresholdDto>> Update(Guid id, UpsertThresholdRequest request, CancellationToken ct) =>
        Ok(await thresholdService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await thresholdService.DeleteAsync(id, ct);
        return NoContent();
    }
}
