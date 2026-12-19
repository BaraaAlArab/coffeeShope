using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.ViewModels;

public class PosViewModel
{
    public List<Product> Products { get; set; } = new();
    public Cart Cart { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? SelectedCategory { get; set; }
}
