using LootHub.Client.Application.DTOs.Order;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Models;
using LootHub.Client.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Controllers;

[Authorize]
public class CheckoutController(
    ICartService cartService,
    IAddressService addressService,
    IOrderService orderService
    ) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        if(cartService.Count() == 0)
        {
            TempData["Error"] = "Sepetin boş.";
            return RedirectToAction("Index", "Cart");
        }

        var addresses = await addressService.GetAllAsync(ct);
        var model = new CheckoutViewModel
        {
            Items = cartService.GetItems(),
            Addresses = addresses.Data ?? []
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model, CancellationToken ct = default)
    {
        var basket = cartService.GetItems();
        if (basket.Count == 0)
             return RedirectToAction("Index", "Cart");

        if (!ModelState.IsValid)
        {
            model.Items = basket;
            model.Addresses = (await addressService.GetAllAsync(ct)).Data ?? [];
            return View(model);
        }

        var items = basket.Select(x => new OrderItemRequest(x.ProductId, x.Quantity)).ToList();
        var order = await orderService.CreateAsync(new CreateOrderRequest(model.AddressId!.Value, items),ct);
        if (!order.IsSuccess)
        {
            TempData["Error"] = order.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        cartService.Clear();

        var payment = await orderService.StartPaymentAsync(order.Data!.OrderNumber, ct);
        if (!payment.IsSuccess)
        {
            TempData["Error"] = "Siparişin oluşturuldu ama ödeme başlatılamadı. Siparişlerim'den tekrar deneyebilirsin.";
            return RedirectToAction("Detail", "Orders", new { orderNumber = order.Data.OrderNumber });
        }

        return Redirect(payment.Data!.PaymentUrl);
    }

    [HttpPost]
    [AllowAnonymous]
    public IActionResult Callback([FromQuery] string orderNumber, [FromForm] string token) => RedirectToAction(nameof(Result), new { orderNumber, token });


    [HttpGet]
    public async Task<IActionResult> Result(string orderNumber, string token , CancellationToken ct = default)
    {
        var verify = await orderService.VerifyPaymentAsync(orderNumber, token, ct);
        if (verify.IsSuccess)
            return View(new PaymentResultViewModel { IsSuccess = true, OrderNumber = orderNumber, Order = verify.Data });

        var order = await orderService.GetByOrderNumberAsync(orderNumber, ct);
        if (order.Data?.Status == OrderStatus.Paid)
            return View(new PaymentResultViewModel { IsSuccess = true, OrderNumber = orderNumber, Order = order.Data });

        return View(new PaymentResultViewModel
        {
            IsSuccess = false,
            OrderNumber = orderNumber,
            Order = order.Data,
            ErrorMessage = verify.ErrorMessage
        });
    }
}
