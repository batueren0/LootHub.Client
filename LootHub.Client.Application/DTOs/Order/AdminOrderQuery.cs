namespace LootHub.Client.Application.DTOs.Order;

public sealed class AdminOrderQuery
{
    public OrderStatus? Status { get; set; }
    public string? Search {  get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
