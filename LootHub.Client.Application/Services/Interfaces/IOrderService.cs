using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Order;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IOrderService
{
    Task<ServiceResult<OrderDetailResponse>> CreateAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<ServiceResult<OrderDetailResponse>> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
    Task<ServiceResult<StartPaymentResponse>> StartPaymentAsync(string orderNumber, CancellationToken ct = default);
    Task<ServiceResult<OrderDetailResponse>> VerifyPaymentAsync(string orderNumber, string token, CancellationToken ct = default);
    Task<ServiceResult<IReadOnlyList<OrderSummaryResponse>>> GetMyOrdersAsync(CancellationToken ct = default);
    Task<ServiceResult> CancelAsync(string orderNumber, CancellationToken ct = default);
}
