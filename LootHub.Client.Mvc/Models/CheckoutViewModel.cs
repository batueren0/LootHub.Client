using LootHub.Client.Application.DTOs.Address;
using System.ComponentModel.DataAnnotations;

namespace LootHub.Client.Mvc.Models;

public class CheckoutViewModel
{

    public List<CartItem> Items { get; set; } = [];
    public IReadOnlyList<AddressResponse> Addresses { get; set; } = [];

    [Required(ErrorMessage = "Bir teslimat adresi seç.")]
    public Guid? AddressId { get; set; }
    public decimal Total => Items.Sum(x => x.LineTotal);
}
