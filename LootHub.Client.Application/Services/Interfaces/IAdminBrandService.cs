using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Brand;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IAdminBrandService
{
    Task<ServiceResult> CreateAsync(CreateBrandRequest request, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(Guid id, UpdateBrandRequest request, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default);
}
