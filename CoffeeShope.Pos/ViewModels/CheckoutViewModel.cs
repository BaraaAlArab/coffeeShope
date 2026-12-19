using System.ComponentModel.DataAnnotations;
using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.ViewModels;

public class CheckoutViewModel
{
    public Cart Cart { get; set; } = new();

    [Required(ErrorMessage = "Choose a payment method.")]
    public string PaymentMethod { get; set; } = "Cash";

    [Range(0, 1000000, ErrorMessage = "Enter a valid amount.")]
    public decimal? AmountPaid { get; set; }
}
