using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController(IUserService userService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<UserAdminDto>>> GetAll(CancellationToken ct) =>
        Ok(await userService.GetAllAsync(ct));

    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await userService.SetActiveAsync(id, true, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        await userService.SetActiveAsync(id, false, ct);
        return NoContent();
    }
}
