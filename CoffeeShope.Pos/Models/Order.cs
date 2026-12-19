namespace CoffeeShope.Pos.Models;

public class OrderLine
{
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public decimal AmountPaid { get; set; }
    public decimal Change { get; set; }
    public List<OrderLine> Lines { get; set; } = new();

    public int TotalQuantity => Lines.Sum(l => l.Quantity);
    public decimal Total => Lines.Sum(l => l.LineTotal);
}
