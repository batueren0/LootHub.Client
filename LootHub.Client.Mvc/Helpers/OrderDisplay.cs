using LootHub.Client.Application.DTOs.Order;
using Microsoft.AspNetCore.Rewrite;

namespace LootHub.Client.Mvc.Helpers;

public static class OrderDisplay
{
    public static string StatusLabel(OrderStatus status) => status switch
    {
        OrderStatus.PendingPayment => "Ödeme bekliyor",
        OrderStatus.Paid => "Ödendi",
        OrderStatus.Shipped => "Kargoda",
        OrderStatus.Delivered => "Teslim edildi",
        OrderStatus.Cancelled => "İptal edildi",
        OrderStatus.Returned => "İade edildi",
        _ => status.ToString()
    };

    public static string StatusIcon(OrderStatus status) => status switch
    {
        OrderStatus.PendingPayment => "bi-hourglass-split",
        OrderStatus.Paid => "bi-credit-card",
        OrderStatus.Shipped => "bi-truck",
        OrderStatus.Delivered => "bi-check-circle",
        OrderStatus.Cancelled => "bi-x-circle",
        OrderStatus.Returned => "bi-arrow-counterclockwise",
        _ => "bi-circle"
    };
}
