using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Brand;
using LootHub.Client.Application.Services.Interfaces;
using System.Net.Http.Json;

namespace LootHub.Client.Application.Services.Features;

public class AdminBrandService(IHttpClientFactory httpClientFactory) : IAdminBrandService
{
    public async Task<ServiceResult> CreateAsync(CreateBrandRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsJsonAsync("brands", request, ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.DeleteAsync($"brands/{id}", ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> UpdateAsync(Guid id, UpdateBrandRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PutAsJsonAsync($"brands/{id}", request, ct);

        return await response.ToResultAsync();
    }
}
