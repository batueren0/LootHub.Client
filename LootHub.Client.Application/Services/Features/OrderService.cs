using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.Services.Interfaces;
using System.Net.Http.Json;

namespace LootHub.Client.Application.Services.Features;

public class OrderService(IHttpClientFactory httpClientFactory) : IOrderService
{
    public async Task<ServiceResult> CancelAsync(string orderNumber, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsync($"orders/{Uri.EscapeDataString(orderNumber)}/cancel", null, ct);

        return await response.ToResultAsync();
    }

    public async Task<ServiceResult<OrderDetailResponse>> CreateAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsJsonAsync("orders", request ,ct);

        return await response.ToResultAsync<OrderDetailResponse>();
    }

    public async Task<ServiceResult<OrderDetailResponse>> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync($"orders/{Uri.EscapeDataString(orderNumber)}", ct);

        return await response.ToResultAsync<OrderDetailResponse>();
    }

    public async Task<ServiceResult<IReadOnlyList<OrderSummaryResponse>>> GetMyOrdersAsync(CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.GetAsync("orders", ct);

        return await response.ToResultAsync<IReadOnlyList<OrderSummaryResponse>>();
    }

    public async Task<ServiceResult<StartPaymentResponse>> StartPaymentAsync(string orderNumber, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsync($"orders/{Uri.EscapeDataString(orderNumber)}/payments", null, ct);

        return await response.ToResultAsync<StartPaymentResponse>();
    }

    public async Task<ServiceResult<OrderDetailResponse>> VerifyPaymentAsync(string orderNumber, string token, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient(ApiClient.Name);
        var response = await client.PostAsJsonAsync($"orders/{Uri.EscapeDataString(orderNumber)}/payments/verify", new VerifyPaymentRequest(token), ct);

        return await response.ToResultAsync<OrderDetailResponse>();
    }
}
