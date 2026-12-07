using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Property;
using LootHub.Client.Application.Services.Interfaces;
using System.Net.Http.Json;

namespace LootHub.Client.Application.Services.Features;

public class PropertyService(IHttpClientFactory httpClientFactory) : IPropertyService
{
    public async Task<ServiceResult> CreateAsync(CreatePropertyRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsJsonAsync("properties", request, ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.DeleteAsync($"properties/{id}", ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult<IReadOnlyList<PropertyResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync("properties", ct);

        return await response.ToResultAsync<IReadOnlyList<PropertyResponse>>();
    }

    public async Task<ServiceResult> UpdateAsync(Guid id, UpdatePropertyRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PutAsJsonAsync($"properties/{id}", request, ct);

        return await response.ToResultAsync();
    }
}
