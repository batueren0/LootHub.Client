using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Property;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IPropertyService
{
    Task<ServiceResult<IReadOnlyList<PropertyResponse>>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult> CreateAsync(CreatePropertyRequest request, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(Guid id, UpdatePropertyRequest request, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default);
}
