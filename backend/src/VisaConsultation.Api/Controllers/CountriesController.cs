using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/countries")]
[AllowAnonymous]
public class CountriesController(ICountryService countryService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CountryDto>>> GetAll(CancellationToken ct) =>
        Ok(await countryService.GetAllAsync(ct));
}
