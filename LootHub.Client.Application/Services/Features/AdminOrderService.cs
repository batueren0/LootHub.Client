using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.Services.Interfaces;
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;

namespace LootHub.Client.Application.Services.Features;

public class AdminOrderService(IHttpClientFactory httpClientFactory) : IAdminOrderService
{
    public async Task<ServiceResult> CancelAsync(string orderNumber, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsync($"admin/orders/{Uri.EscapeDataString(orderNumber)}/cancel", null, ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult<OrderDetailResponse>> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync($"admin/orders/{Uri.EscapeDataString(orderNumber)}", ct);

        return await response.ToResultAsync<OrderDetailResponse>();
    }

    public async Task<ServiceResult<PagedResult<OrderSummaryResponse>>> GetPagedAsync(AdminOrderQuery query, CancellationToken ct = default)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["page"] = query.Page.ToString(),
            ["pageSize"] = query.PageSize.ToString(),
        };
        if (!string.IsNullOrWhiteSpace(query.Search))
            parameters["search"] = query.Search.Trim();
        if (query.Status.HasValue)
            parameters["status"] = query.Status.ToString();

        var url = QueryHelpers.AddQueryString("admin/orders", parameters);

        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync(url, ct);

        return await response.ToResultAsync<PagedResult<OrderSummaryResponse>>();
    }

    public async Task<ServiceResult> ReturnAsync(string orderNumber, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsync($"admin/orders/{Uri.EscapeDataString(orderNumber)}/return", null, ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult> UpdateStatusAsync(string orderNumber, OrderStatus status, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PatchAsJsonAsync($"admin/orders/{Uri.EscapeDataString(orderNumber)}/status", new UpdateOrderStatusRequest(status), ct);

        return await response.ToResultAsync();
    }
}
