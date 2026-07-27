using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/menu")]
[AllowAnonymous]
public class MenuController(IMenuService menuService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MenuItemDto>>> GetMenu(CancellationToken ct) =>
        Ok(await menuService.GetForRoleAsync(CurrentRole, ct));
}
