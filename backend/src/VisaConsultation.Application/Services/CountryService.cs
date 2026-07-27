using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;

namespace VisaConsultation.Application.Services;

public class CountryService(ICountryRepository countryRepository) : ICountryService
{
    public async Task<List<CountryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var countries = await countryRepository.GetAllAsync(ct);
        return countries
            .OrderBy(c => c.Name)
            .Select(ToDto)
            .ToList();
    }

    public async Task<CountryDto> CreateAsync(UpsertCountryRequest request, CancellationToken ct = default)
    {
        var country = new Country
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            IsoCode = request.IsoCode.Trim().ToUpperInvariant(),
            RiskCategory = ParseRiskCategory(request.RiskCategory)
        };

        await countryRepository.AddAsync(country, ct);
        await countryRepository.SaveChangesAsync(ct);
        return ToDto(country);
    }

    public async Task<CountryDto> UpdateAsync(Guid id, UpsertCountryRequest request, CancellationToken ct = default)
    {
        var country = await countryRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Country not found.");

        country.Name = request.Name.Trim();
        country.IsoCode = request.IsoCode.Trim().ToUpperInvariant();
        country.RiskCategory = ParseRiskCategory(request.RiskCategory);

        countryRepository.Update(country);
        await countryRepository.SaveChangesAsync(ct);
        return ToDto(country);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var country = await countryRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Country not found.");

        countryRepository.Remove(country);
        await countryRepository.SaveChangesAsync(ct);
    }

    private static CountryRiskCategory ParseRiskCategory(string value)
    {
        if (!Enum.TryParse<CountryRiskCategory>(value, true, out var parsed))
        {
            throw new ValidationAppException($"Unknown risk category '{value}'.");
        }
        return parsed;
    }

    private static CountryDto ToDto(Country c) => new(c.Id, c.Name, c.IsoCode, c.RiskCategory.ToString());
}
