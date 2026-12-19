namespace CoffeeShope.Data.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Coffee";
    public decimal Price { get; set; }
}
