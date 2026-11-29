using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Controllers;

[Authorize]
public class OrdersController(IOrderService orderService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var result = await orderService.GetMyOrdersAsync(ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
        }
        return View(result.Data ?? []);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(string orderNumber, CancellationToken ct = default)
    {
        var result = await orderService.GetByOrderNumberAsync(orderNumber, ct);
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
    public async Task<IActionResult> Pay(string orderNumber, CancellationToken ct = default)
    {
        var result = await orderService.StartPaymentAsync(orderNumber, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Detail), new { orderNumber });
        }

        return Redirect(result.Data!.PaymentUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(string orderNumber, CancellationToken ct = default)
    {
        var result = await orderService.CancelAsync(orderNumber, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Detail), new { orderNumber });
        }
        TempData["Success"] = "Siparişin iptal edildi.";
        return RedirectToAction(nameof(Detail), new { orderNumber });
    }
}
