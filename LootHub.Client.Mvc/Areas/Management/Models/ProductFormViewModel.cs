using LootHub.Client.Application.DTOs.Brand;
using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.DTOs.Property;
using System.ComponentModel.DataAnnotations;

namespace LootHub.Client.Mvc.Areas.Management.Models;

public class ProductFormViewModel
{
    public Guid? Id { get; set; }

    public string? Slug { get; set; }

    [Required(ErrorMessage = "İsim boş olamaz.")]
    [MaxLength(128, ErrorMessage = "128 karakterden fazla olamaz.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama boş olamaz.")]
    [Length(20, 4000, ErrorMessage = "Açıklama 20 ile 4000 karakter arasında olmalı.")]
    public string Description { get; set; } = string.Empty;
  
    [Range(0.01, 10_000_000, ErrorMessage = "Fiyat 0'dan büyük olmalı.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stok 0 veya daha büyük olmalı.")]
    public int Stock { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin (https://...).")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Marka seçin.")]
    public Guid? BrandId { get; set; }

    [Required(ErrorMessage = "Kategori seçin.")]
    public Guid? CategoryId { get; set; }

    public List<PropertyRowViewModel> Properties { get; set; } = [];

    public IReadOnlyList<BrandResponse> Brands { get; set; } = [];
    public IReadOnlyList<CategoryResponse> Categories { get; set; } = [];
    public IReadOnlyList<PropertyResponse> AllProperties { get; set; } = [];
}
