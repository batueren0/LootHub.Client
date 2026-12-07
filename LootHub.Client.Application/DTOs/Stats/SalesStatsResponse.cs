namespace LootHub.Client.Application.DTOs.Stats;

public sealed record SalesStatsResponse(
    IReadOnlyList<DailySalesResponse> Days,
    decimal TotalRevenue,
    int TotalOrders
    );
