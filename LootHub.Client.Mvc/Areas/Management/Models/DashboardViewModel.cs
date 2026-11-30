using LootHub.Client.Application.DTOs.Order;

namespace LootHub.Client.Mvc.Areas.Management.Models;

public class DashboardViewModel
{
    public int PaidCount { get; set; }
    public int ShippedCount { get; set; }
    public int PendingPaymentCount { get; set; }
    public int ProductCount { get; set; }
    public IReadOnlyList<OrderSummaryResponse> OrdersToShip { get; set; } = [];

}
