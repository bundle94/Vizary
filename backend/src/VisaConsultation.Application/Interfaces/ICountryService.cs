using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface ICountryService
{
    Task<List<CountryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CountryDto> CreateAsync(UpsertCountryRequest request, CancellationToken ct = default);
    Task<CountryDto> UpdateAsync(Guid id, UpsertCountryRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
