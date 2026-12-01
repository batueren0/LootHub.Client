using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Areas.Management.Models;
using LootHub.Client.Mvc.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class OrdersController(IAdminOrderService adminOrderService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] AdminOrderQuery query, CancellationToken ct = default)
    {
        var result = await adminOrderService.GetPagedAsync(query, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return View(new AdminOrdersViewModel { Query = query, Orders = result.Data ?? new() });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(string orderNumber, CancellationToken ct = default)
    {
        var result = await adminOrderService.GetByOrderNumberAsync(orderNumber, ct);
        if (result.StatusCode == 404)
            return NotFound();
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        return View(result.Data!);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(string orderNumber, OrderStatus status, CancellationToken ct = default)
    {
        var result = await adminOrderService.UpdateStatusAsync(orderNumber, status, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = $"Sipariş durumu güncellendi: {OrderDisplay.StatusLabel(status)}";
        return RedirectToAction(nameof(Detail), new { orderNumber });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(string orderNumber, CancellationToken ct = default)
    {
        var result = await adminOrderService.CancelAsync(orderNumber, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "Sipariş iptal edildi.";
        return RedirectToAction(nameof(Detail), new { orderNumber });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(string orderNumber, CancellationToken ct = default)
    {
        var result = await adminOrderService.ReturnAsync(orderNumber, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "İade alındı, ödeme kartına iade edildi.";

        return RedirectToAction(nameof(Detail), new { orderNumber });
    }
}
