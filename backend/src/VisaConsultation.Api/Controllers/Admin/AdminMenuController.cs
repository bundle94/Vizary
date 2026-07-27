using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/menu-items")]
[Authorize(Roles = "Admin")]
public class AdminMenuController(IMenuService menuService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MenuItemDto>>> GetAll(CancellationToken ct) =>
        Ok(await menuService.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<MenuItemDto>> Create(UpsertMenuItemRequest request, CancellationToken ct) =>
        Ok(await menuService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MenuItemDto>> Update(Guid id, UpsertMenuItemRequest request, CancellationToken ct) =>
        Ok(await menuService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await menuService.DeleteAsync(id, ct);
        return NoContent();
    }
}
