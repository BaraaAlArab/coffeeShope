namespace CoffeeShope.Data.Models;

public class SaleLine
{
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class Sale
{
    public int Id { get; set; }
    public int SaleNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public string BranchName { get; set; } = "Main Branch";
    public string PaymentMethod { get; set; } = "Cash";
    public decimal AmountPaid { get; set; }
    public decimal Change { get; set; }
    public decimal Total { get; set; }
    public List<SaleLine> Lines { get; set; } = new();

    public int TotalQuantity => Lines.Sum(l => l.Quantity);
}
