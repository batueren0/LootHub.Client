using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;

namespace LootHub.Client.Mvc.Areas.Management.Models;

public class AdminProductsViewModel
{
    public ProductQuery Query { get; set; } = new();
    public PagedResult<ProductSummaryResponse> Products { get; set; } = new();
    public IReadOnlyList<CategoryResponse> Categories { get; set; } = [];
}
