namespace VisaConsultation.Application.DTOs;

// Public shape — just enough for the consultation page to match origin/destination
// against active rules client-side, before ever calling the questions endpoint.
public record RuleDto(Guid Id, Guid ToCountryId, List<Guid> FromCountryIds, string Message);

// Admin-facing shape adds the identifying key and active flag.
public record AdminRuleDto(Guid Id, string Key, Guid ToCountryId, List<Guid> FromCountryIds, string Message, bool IsActive);

public record UpsertRuleRequest(string Key, Guid ToCountryId, List<Guid> FromCountryIds, string Message, bool IsActive);
