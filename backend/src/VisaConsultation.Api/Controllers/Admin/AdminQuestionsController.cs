using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/questions")]
[Authorize(Roles = "Admin")]
public class AdminQuestionsController(IQuestionService questionService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminQuestionDto>>> GetAll(CancellationToken ct) =>
        Ok(await questionService.GetAllForAdminAsync(ct));

    [HttpGet("score-summary")]
    public async Task<ActionResult<QuestionScoreSummaryDto>> GetScoreSummary(CancellationToken ct) =>
        Ok(await questionService.GetScoreSummaryAsync(ct));

    [HttpPost]
    public async Task<ActionResult<AdminQuestionDto>> Create(UpsertQuestionRequest request, CancellationToken ct) =>
        Ok(await questionService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AdminQuestionDto>> Update(Guid id, UpsertQuestionRequest request, CancellationToken ct) =>
        Ok(await questionService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await questionService.DeleteAsync(id, ct);
        return NoContent();
    }
}
