using LootHub.Client.Application.Common;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Application.DTOs.Stats;


namespace LootHub.Client.Application.Services.Features;

public class AdminStatsService(IHttpClientFactory httpClientFactory) : IAdminStatsService
{
    public async Task<ServiceResult<SalesStatsResponse>> GetSalesAsync(int days, CancellationToken ct)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync($"admin/stats/sales?days={days}", ct);

        return await response.ToResultAsync<SalesStatsResponse>();
    }
}
