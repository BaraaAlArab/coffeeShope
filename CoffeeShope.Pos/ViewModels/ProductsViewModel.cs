using System.ComponentModel.DataAnnotations;
using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.ViewModels;

public class ProductsViewModel
{
    public List<Product> Products { get; set; } = new();

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(60, ErrorMessage = "Product name cannot be longer than 60 characters.")]
    public string NewName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(30, ErrorMessage = "Category cannot be longer than 30 characters.")]
    public string NewCategory { get; set; } = "Coffee";

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0.")]
    public decimal? NewPrice { get; set; }
}
