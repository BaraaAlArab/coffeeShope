using System.ComponentModel.DataAnnotations;
using CoffeeShope.Mvc.Models;

namespace CoffeeShope.Mvc.ViewModels;

public class OrdersViewModel
{
    public List<Order> Orders { get; set; } = new();

    [Required(ErrorMessage = "Order name is required.")]
    [StringLength(100, ErrorMessage = "Order name cannot be longer than 100 characters.")]
    public string NewOrderName { get; set; } = string.Empty;
}
