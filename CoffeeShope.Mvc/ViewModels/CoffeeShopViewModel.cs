using System.ComponentModel.DataAnnotations;
using CoffeeShope.Data.Models;

namespace CoffeeShope.Mvc.ViewModels;

public class CoffeeShopViewModel
{
    public List<Product> Coffees { get; set; } = new();

    [Required(ErrorMessage = "Coffee type name is required.")]
    [StringLength(60, ErrorMessage = "Coffee type name cannot be longer than 60 characters.")]
    public string NewCoffeeName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(30, ErrorMessage = "Category cannot be longer than 30 characters.")]
    public string NewCategory { get; set; } = "Hot Coffee";

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0.")]
    public decimal? NewCoffeePrice { get; set; }
}
