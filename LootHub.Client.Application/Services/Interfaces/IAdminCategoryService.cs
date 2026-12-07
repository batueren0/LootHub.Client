using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IAdminCategoryService
{
    Task<ServiceResult> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(Guid id , UpdateCategoryRequest request, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default);
}
