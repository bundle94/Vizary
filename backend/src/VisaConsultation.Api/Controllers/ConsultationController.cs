using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/consultation")]
public class ConsultationController(IConsultationService consultationService, IQuestionService questionService) : ApiControllerBase
{
    [HttpGet("questions")]
    [AllowAnonymous]
    public async Task<ActionResult<List<QuestionDto>>> GetQuestions([FromQuery] Guid destinationCountryId, CancellationToken ct) =>
        Ok(await questionService.GetActiveQuestionsForCountryAsync(destinationCountryId, ct));

    [HttpPost("submit")]
    [AllowAnonymous]
    public async Task<ActionResult<ConsultationResultDto>> Submit(SubmitConsultationRequest request, CancellationToken ct) =>
        Ok(await consultationService.SubmitAsync(request, CurrentUserIdOrNull, ct));

    [HttpGet("my-history")]
    [Authorize]
    public async Task<ActionResult<List<ConsultationHistoryItemDto>>> GetMyHistory(CancellationToken ct) =>
        Ok(await consultationService.GetMyHistoryAsync(CurrentUserId, ct));

    [HttpGet("my-history/{sessionId:guid}")]
    [Authorize]
    public async Task<ActionResult<ConsultationHistoryDetailDto>> GetMyResult(Guid sessionId, CancellationToken ct) =>
        Ok(await consultationService.GetMyResultAsync(CurrentUserId, sessionId, ct));
}
