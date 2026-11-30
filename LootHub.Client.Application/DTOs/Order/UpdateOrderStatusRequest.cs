namespace LootHub.Client.Application.DTOs.Order;

public sealed record UpdateOrderStatusRequest(
    OrderStatus Status
    );
