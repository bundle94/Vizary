using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/fees")]
[AllowAnonymous]
public class FeesController(IFeeService feeService) : ApiControllerBase
{
    [HttpGet("{key}")]
    public async Task<ActionResult<PublicFeeDto>> GetByKey(string key, CancellationToken ct) =>
        Ok(await feeService.GetActiveByKeyAsync(key, ct));
}
