using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Property;
using LootHub.Client.Application.Services.Interfaces;

namespace LootHub.Client.Application.Services.Features;

public class PropertyService(IHttpClientFactory httpClientFactory) : IPropertyService
{
    public async Task<ServiceResult<IReadOnlyList<PropertyResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync("properties", ct);

        return await response.ToResultAsync<IReadOnlyList<PropertyResponse>>();
    }
}
