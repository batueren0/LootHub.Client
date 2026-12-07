using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.Services.Interfaces;
using System.Net.Http.Json;

namespace LootHub.Client.Application.Services.Features;

public class AdminCategoryService(IHttpClientFactory httpClientFactory) : IAdminCategoryService
{
    public async Task<ServiceResult> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsJsonAsync("categories", request , ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.DeleteAsync($"categories/{id}", ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PutAsJsonAsync($"categories/{id}", request, ct);

        return await response.ToResultAsync();
    }
}
