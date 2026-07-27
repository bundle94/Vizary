using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/scoring-factors")]
[Authorize(Roles = "Admin")]
public class AdminScoringFactorsController(IScoringFactorService scoringFactorService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ScoringFactorDto>>> GetAll(CancellationToken ct) =>
        Ok(await scoringFactorService.GetAllAsync(ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ScoringFactorDto>> Update(Guid id, UpdateScoringFactorRequest request, CancellationToken ct) =>
        Ok(await scoringFactorService.UpdateAsync(id, request, ct));
}
