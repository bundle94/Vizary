using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/results")]
[Authorize(Roles = "Admin")]
public class AdminResultsController(IConsultationService consultationService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminConsultationSummaryDto>>> GetAll(CancellationToken ct) =>
        Ok(await consultationService.GetAllForAdminAsync(ct));

    [HttpGet("stats")]
    public async Task<ActionResult<ConsultationStatsDto>> GetStats(
        [FromQuery] ConsultationStatsGranularity granularity = ConsultationStatsGranularity.Month, CancellationToken ct = default) =>
        Ok(await consultationService.GetStatsAsync(granularity, ct));

    [HttpGet("top-countries")]
    public async Task<ActionResult<TopCountriesDto>> GetTopCountries(CancellationToken ct) =>
        Ok(await consultationService.GetTopCountriesAsync(ct: ct));

    [HttpGet("guest-count")]
    public async Task<ActionResult<GuestConsultationCountDto>> GetGuestCount(CancellationToken ct) =>
        Ok(new GuestConsultationCountDto(await consultationService.GetGuestConsultationCountAsync(ct)));
}
