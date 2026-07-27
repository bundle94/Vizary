using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace VisaConsultation.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);

    protected Guid? CurrentUserIdOrNull
    {
        get
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    protected string? CurrentRole => User.FindFirstValue(ClaimTypes.Role);
}
