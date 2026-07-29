using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/rules")]
[AllowAnonymous]
public class RulesController(IRuleService ruleService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RuleDto>>> GetActive(CancellationToken ct) =>
        Ok(await ruleService.GetActiveAsync(ct));
}
