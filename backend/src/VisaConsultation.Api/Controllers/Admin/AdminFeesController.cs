using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/fees")]
[Authorize(Roles = "Admin")]
public class AdminFeesController(IFeeService feeService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<FeeDto>>> GetAll(CancellationToken ct) =>
        Ok(await feeService.GetAllForAdminAsync(ct));

    [HttpPost]
    public async Task<ActionResult<FeeDto>> Create(UpsertFeeRequest request, CancellationToken ct) =>
        Ok(await feeService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FeeDto>> Update(Guid id, UpsertFeeRequest request, CancellationToken ct) =>
        Ok(await feeService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await feeService.DeleteAsync(id, ct);
        return NoContent();
    }
}
