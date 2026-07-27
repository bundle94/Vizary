using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/countries")]
[Authorize(Roles = "Admin")]
public class AdminCountriesController(ICountryService countryService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CountryDto>>> GetAll(CancellationToken ct) =>
        Ok(await countryService.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<CountryDto>> Create(UpsertCountryRequest request, CancellationToken ct) =>
        Ok(await countryService.CreateAsync(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CountryDto>> Update(Guid id, UpsertCountryRequest request, CancellationToken ct) =>
        Ok(await countryService.UpdateAsync(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await countryService.DeleteAsync(id, ct);
        return NoContent();
    }
}
