using VisaConsultation.Application.DTOs;

namespace VisaConsultation.Application.Interfaces;

public interface IFeeService
{
    Task<PublicFeeDto> GetActiveByKeyAsync(string key, CancellationToken ct = default);
    Task<List<FeeDto>> GetAllForAdminAsync(CancellationToken ct = default);
    Task<FeeDto> CreateAsync(UpsertFeeRequest request, CancellationToken ct = default);
    Task<FeeDto> UpdateAsync(Guid id, UpsertFeeRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
