using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Property;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IPropertyService
{
    Task<ServiceResult<IReadOnlyList<PropertyResponse>>> GetAllAsync(CancellationToken ct = default);
}
