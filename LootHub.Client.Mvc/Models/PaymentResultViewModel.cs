using LootHub.Client.Application.DTOs.Order;

namespace LootHub.Client.Mvc.Models;

public class PaymentResultViewModel
{
    public bool IsSuccess { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderDetailResponse? Order { get; set; }
    public string? ErrorMessage { get; set; }
}
