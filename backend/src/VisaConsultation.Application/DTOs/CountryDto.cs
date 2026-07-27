namespace VisaConsultation.Application.DTOs;

public record CountryDto(Guid Id, string Name, string IsoCode, string RiskCategory);

public record UpsertCountryRequest(string Name, string IsoCode, string RiskCategory);
