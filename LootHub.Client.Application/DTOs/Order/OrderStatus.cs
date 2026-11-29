namespace LootHub.Client.Application.DTOs.Order;

public enum OrderStatus
{
    PendingPayment,
    Paid,
    Shipped,
    Delivered,
    Cancelled,
    Returned
}
