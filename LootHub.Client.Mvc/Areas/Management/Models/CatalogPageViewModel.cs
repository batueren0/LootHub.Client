using System.ComponentModel.DataAnnotations;

namespace LootHub.Client.Mvc.Areas.Management.Models;

public class CatalogPageViewModel
{
    public Guid? EditId { get; set; }

    [Required(ErrorMessage = "İsim boş olamaz.")]
    [MaxLength(100, ErrorMessage = "100 karakterden fazla olamaz.")]
    public string Name { get; set; } = string.Empty;
    public IReadOnlyList<CatalogItemViewModel> Items { get; set; } = [];
    public string Title { get; set; } = string.Empty;
    public string ItemLabel { get; set; } = string.Empty;
    public string NavKey { get; set; } = string.Empty;
    public bool ShowSlug { get; set; }
}
