namespace LootHub.Client.Mvc.Areas.Management.Models;

public class CatalogItemViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
}
