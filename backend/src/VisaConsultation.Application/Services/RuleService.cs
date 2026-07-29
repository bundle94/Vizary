using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Services;

public class RuleService(IRuleRepository repository, ICountryRepository countryRepository) : IRuleService
{
    public async Task<List<RuleDto>> GetActiveAsync(CancellationToken ct = default)
    {
        var rules = await repository.GetActiveWithCountriesAsync(ct);
        return rules
            .Select(r => new RuleDto(r.Id, r.ToCountryId, r.FromCountries.Select(c => c.Id).ToList(), r.Message))
            .ToList();
    }

    public async Task<List<AdminRuleDto>> GetAllForAdminAsync(CancellationToken ct = default)
    {
        var rules = await repository.GetAllWithCountriesAsync(ct);
        return rules.Select(ToAdminDto).ToList();
    }

    public async Task<AdminRuleDto> CreateAsync(UpsertRuleRequest request, CancellationToken ct = default)
    {
        var toCountry = await countryRepository.GetByIdAsync(request.ToCountryId, ct)
            ?? throw new NotFoundException("Destination country not found.");

        var rule = new Rule
        {
            Id = Guid.NewGuid(),
            Key = request.Key.Trim(),
            ToCountryId = toCountry.Id,
            Message = request.Message.Trim(),
            IsActive = request.IsActive
        };

        await ApplyFromCountriesAsync(rule, request.FromCountryIds, ct);

        await repository.AddAsync(rule, ct);
        await repository.SaveChangesAsync(ct);
        return ToAdminDto(rule);
    }

    public async Task<AdminRuleDto> UpdateAsync(Guid id, UpsertRuleRequest request, CancellationToken ct = default)
    {
        var rule = await repository.GetByIdWithCountriesAsync(id, ct)
            ?? throw new NotFoundException("Rule not found.");

        var toCountry = await countryRepository.GetByIdAsync(request.ToCountryId, ct)
            ?? throw new NotFoundException("Destination country not found.");

        rule.Key = request.Key.Trim();
        rule.ToCountryId = toCountry.Id;
        rule.Message = request.Message.Trim();
        rule.IsActive = request.IsActive;

        await ApplyFromCountriesAsync(rule, request.FromCountryIds, ct);

        repository.Update(rule);
        await repository.SaveChangesAsync(ct);
        return ToAdminDto(rule);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var rule = await repository.GetByIdWithCountriesAsync(id, ct)
            ?? throw new NotFoundException("Rule not found.");

        repository.Remove(rule);
        await repository.SaveChangesAsync(ct);
    }

    private async Task ApplyFromCountriesAsync(Rule rule, List<Guid> fromCountryIds, CancellationToken ct)
    {
        rule.FromCountries.Clear();

        var distinctIds = fromCountryIds.Distinct().ToList();
        if (distinctIds.Count == 0)
        {
            throw new ValidationAppException("Select at least one origin country.");
        }

        var countries = await countryRepository.FindAsync(c => distinctIds.Contains(c.Id), ct);
        if (countries.Count != distinctIds.Count)
        {
            throw new ValidationAppException("One or more selected origin countries could not be found.");
        }

        foreach (var country in countries)
        {
            rule.FromCountries.Add(country);
        }
    }

    private static AdminRuleDto ToAdminDto(Rule r) =>
        new(r.Id, r.Key, r.ToCountryId, r.FromCountries.Select(c => c.Id).ToList(), r.Message, r.IsActive);
}
