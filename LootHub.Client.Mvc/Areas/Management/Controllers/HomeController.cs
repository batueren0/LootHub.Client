using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Areas.Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class HomeController(
    IAdminOrderService adminOrderService,
    IProductService productService,
    IAdminStatsService adminStatsService
    ) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var paid = await adminOrderService.GetPagedAsync(new AdminOrderQuery
        {
            Status = OrderStatus.Paid,
            PageSize = 5
        }, ct);

        var shipped = await adminOrderService.GetPagedAsync(new AdminOrderQuery
        {
            Status = OrderStatus.Shipped,
            PageSize = 1
        }, ct);

        var pending = await adminOrderService.GetPagedAsync(new AdminOrderQuery
        {
            Status = OrderStatus.PendingPayment,
            PageSize = 1
        }, ct);

        var products = await productService.GetPagedAsync(new ProductQuery { PageSize = 1 }, ct);

        var sales = await adminStatsService.GetSalesAsync(30 ,ct);

        var model = new DashboardViewModel
        {
            PaidCount = paid.Data?.TotalCount ?? 0,
            ShippedCount = shipped.Data?.TotalCount ?? 0,
            PendingPaymentCount = pending.Data?.TotalCount ?? 0,
            ProductCount = products.Data?.TotalCount ?? 0,
            OrdersToShip = paid.Data?.Items ?? [],
            Sales = sales.Data
        };

        return View(model);
    }
}
