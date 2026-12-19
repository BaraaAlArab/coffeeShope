using System.ComponentModel.DataAnnotations;
using CoffeeShope.Mvc.Models;

namespace CoffeeShope.Mvc.ViewModels;

public class CoffeeShopViewModel
{
    public List<CoffeeType> Coffees { get; set; } = new();

    [Required(ErrorMessage = "Coffee type name is required.")]
    [StringLength(100, ErrorMessage = "Coffee type name cannot be longer than 100 characters.")]
    public string NewCoffeeName { get; set; } = string.Empty;
}
