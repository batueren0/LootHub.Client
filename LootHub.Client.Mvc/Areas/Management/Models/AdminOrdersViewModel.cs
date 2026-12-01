using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Order;

namespace LootHub.Client.Mvc.Areas.Management.Models;

public class AdminOrdersViewModel
{
    public AdminOrderQuery Query { get; set; } = new();
    public PagedResult<OrderSummaryResponse> Orders { get; set; } = new();
}
