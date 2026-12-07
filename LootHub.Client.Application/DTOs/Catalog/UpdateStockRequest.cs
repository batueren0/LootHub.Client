namespace LootHub.Client.Application.DTOs.Catalog;

public sealed record UpdateStockRequest(
    StockAction Action,
    int Quantity
    );
