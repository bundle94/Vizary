using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Services;

public class FeeService(IFeeRepository repository) : IFeeService
{
    public async Task<PublicFeeDto> GetActiveByKeyAsync(string key, CancellationToken ct = default)
    {
        var fee = await repository.GetByKeyAsync(key, ct);
        if (fee is null || !fee.IsActive)
        {
            throw new NotFoundException("Fee not found.");
        }
        return new PublicFeeDto(fee.Key, fee.Amount, fee.Currency);
    }

    public async Task<List<FeeDto>> GetAllForAdminAsync(CancellationToken ct = default)
    {
        var fees = await repository.GetAllAsync(ct);
        return fees.OrderBy(f => f.Key).Select(ToDto).ToList();
    }

    public async Task<FeeDto> CreateAsync(UpsertFeeRequest request, CancellationToken ct = default)
    {
        var key = request.Key.Trim();
        var existing = await repository.GetByKeyAsync(key, ct);
        if (existing is not null)
        {
            throw new ConflictException("A fee with this key already exists.");
        }

        var fee = new Fee
        {
            Id = Guid.NewGuid(),
            Key = key,
            Amount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            IsActive = request.IsActive
        };

        await repository.AddAsync(fee, ct);
        await repository.SaveChangesAsync(ct);
        return ToDto(fee);
    }

    public async Task<FeeDto> UpdateAsync(Guid id, UpsertFeeRequest request, CancellationToken ct = default)
    {
        var fee = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Fee not found.");

        fee.Key = request.Key.Trim();
        fee.Amount = request.Amount;
        fee.Currency = request.Currency.Trim().ToUpperInvariant();
        fee.IsActive = request.IsActive;

        repository.Update(fee);
        await repository.SaveChangesAsync(ct);
        return ToDto(fee);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var fee = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Fee not found.");

        repository.Remove(fee);
        await repository.SaveChangesAsync(ct);
    }

    private static FeeDto ToDto(Fee f) => new(f.Id, f.Key, f.Amount, f.Currency, f.IsActive);
}
