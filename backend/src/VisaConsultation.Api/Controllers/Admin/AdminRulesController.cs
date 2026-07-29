using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/rules")]
[Authorize(Roles = "Admin")]
public class AdminRulesController(IRuleService ruleService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminRuleDto>>> GetAll(CancellationToken ct) =>
        Ok(await ruleService.GetAllForAdminAsync(ct));

    [HttpPost]
    public async Task<ActionResult<AdminRuleDto>> Create(UpsertRuleRequest request, CancellationToken ct) =>
        Ok(await ruleService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AdminRuleDto>> Update(Guid id, UpsertRuleRequest request, CancellationToken ct) =>
        Ok(await ruleService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await ruleService.DeleteAsync(id, ct);
        return NoContent();
    }
}
