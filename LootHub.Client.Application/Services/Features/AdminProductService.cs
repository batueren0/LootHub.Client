using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.Services.Interfaces;
using System.Net.Http.Json;

namespace LootHub.Client.Application.Services.Features;

public class AdminProductService(IHttpClientFactory httpClientFactory) : IAdminProductService
{
    public async Task<ServiceResult<ProductDetailResponse>> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsJsonAsync("products", request, ct);

        return await response.ToResultAsync<ProductDetailResponse>();
    }

    public async Task<ServiceResult> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PutAsJsonAsync($"products/{id}", request, ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.DeleteAsync($"products/{id}", ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> UpdateStockAsync(Guid id, UpdateStockRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PatchAsJsonAsync($"products/{id}/stock", request, ct);

        return await response.ToResultAsync();
    }
}
