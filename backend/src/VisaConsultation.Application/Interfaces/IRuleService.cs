using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IRuleService
{
    Task<List<RuleDto>> GetActiveAsync(CancellationToken ct = default);
    Task<List<AdminRuleDto>> GetAllForAdminAsync(CancellationToken ct = default);
    Task<AdminRuleDto> CreateAsync(UpsertRuleRequest request, CancellationToken ct = default);
    Task<AdminRuleDto> UpdateAsync(Guid id, UpsertRuleRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
