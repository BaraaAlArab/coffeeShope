namespace CoffeeShope.Pos.Models;

public class Cart
{
    public List<CartItem> Items { get; set; } = new();

    public bool IsEmpty => Items.Count == 0;

    public int TotalQuantity => Items.Sum(i => i.Quantity);

    public decimal Total => Items.Sum(i => i.LineTotal);
}
