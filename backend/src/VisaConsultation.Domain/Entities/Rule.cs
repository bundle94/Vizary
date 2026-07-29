namespace VisaConsultation.Domain.Entities;

/// <summary>
/// A hard block on a specific origin→destination combination — if the applicant's chosen
/// origin is in <see cref="FromCountries"/> and their destination is <see cref="ToCountry"/>,
/// the consultation is refused outright (never scored) and <see cref="Message"/> is shown
/// instead. Distinct from <see cref="ScoringFactor"/>, which only adjusts score.
/// </summary>
public class Rule
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;

    public Guid ToCountryId { get; set; }
    public Country? ToCountry { get; set; }

    public string Message { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Country> FromCountries { get; set; } = new List<Country>();
}
