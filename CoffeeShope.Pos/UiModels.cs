using System.ComponentModel;
using System.Globalization;
using CoffeeShope.Data.Models;

namespace CoffeeShope.Pos;

public static class MoneyFormat
{
    private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");

    public static string Format(decimal amount) => amount.ToString("C2", Usd);
}

public class ProductCard
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string PriceText => MoneyFormat.Format(Price);

    public static ProductCard From(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Category = product.Category,
        Price = product.Price
    };
}

public class ProductRow
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string PriceText => MoneyFormat.Format(Price);
}

public class CartLine : INotifyPropertyChanged
{
    private int _quantity;

    public int ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public string UnitPriceText => MoneyFormat.Format(UnitPrice) + " each";

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity == value)
            {
                return;
            }

            _quantity = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LineTotalText)));
        }
    }

    public decimal LineTotal => UnitPrice * Quantity;
    public string LineTotalText => MoneyFormat.Format(LineTotal);

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class SaleRow
{
    public int SaleNumber { get; init; }
    public string NumberText => "#" + SaleNumber;
    public string DateText { get; init; } = string.Empty;
    public string BranchName { get; init; } = string.Empty;
    public string PaymentMethod { get; init; } = string.Empty;
    public string ItemsText { get; init; } = string.Empty;
    public string TotalText { get; init; } = string.Empty;
}
