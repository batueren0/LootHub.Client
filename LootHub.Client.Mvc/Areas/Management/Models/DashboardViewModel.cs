using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.DTOs.Stats;

namespace LootHub.Client.Mvc.Areas.Management.Models;

public class DashboardViewModel
{
    public int PaidCount { get; set; }
    public int ShippedCount { get; set; }
    public int PendingPaymentCount { get; set; }
    public int ProductCount { get; set; }
    public SalesStatsResponse? Sales { get; set; }
    public IReadOnlyList<OrderSummaryResponse> OrdersToShip { get; set; } = [];

}
