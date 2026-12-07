using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IAdminProductService
{
    Task<ServiceResult<ProductDetailResponse>> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ServiceResult> UpdateStockAsync(Guid id, UpdateStockRequest request, CancellationToken ct = default);
}
