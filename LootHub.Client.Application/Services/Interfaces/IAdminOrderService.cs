using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Order;

namespace LootHub.Client.Application.Services.Interfaces;

public interface IAdminOrderService
{
    Task<ServiceResult<PagedResult<OrderSummaryResponse>>> GetPagedAsync(AdminOrderQuery query, CancellationToken ct = default);
    Task<ServiceResult<OrderDetailResponse>> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
    Task<ServiceResult> UpdateStatusAsync(string orderNumber, OrderStatus status, CancellationToken ct = default);
    Task<ServiceResult> CancelAsync(string orderNumber, CancellationToken ct = default);
    Task<ServiceResult> ReturnAsync(string orderNumber, CancellationToken ct = default);
}
