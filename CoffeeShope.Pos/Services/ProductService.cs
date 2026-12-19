using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.Services;

/// <summary>
/// In-memory product catalog, seeded with a small coffee shop menu.
/// </summary>
public class ProductService
{
    private readonly List<Product> _products = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public ProductService()
    {
        Seed();
    }

    private void Seed()
    {
        var seed = new (string Name, string Category, decimal Price)[]
        {
            ("Espresso", "Hot Coffee", 3.00m),
            ("Latte", "Hot Coffee", 4.50m),
            ("Cappuccino", "Hot Coffee", 4.25m),
            ("Turkish Coffee", "Hot Coffee", 3.50m),
            ("Arabic Coffee", "Hot Coffee", 3.75m),
            ("Mocha", "Hot Coffee", 4.75m),
            ("Americano", "Hot Coffee", 3.25m),
            ("Iced Coffee", "Cold Coffee", 4.00m),
            ("Iced Latte", "Cold Coffee", 5.00m),
            ("Iced Mocha", "Cold Coffee", 5.25m),
            ("Croissant", "Bakery", 2.50m),
            ("Muffin", "Bakery", 2.75m),
            ("Cheesecake", "Bakery", 4.25m),
            ("Water", "Drinks", 1.50m),
            ("Orange Juice", "Drinks", 3.00m)
        };

        foreach (var item in seed)
        {
            Add(item.Name, item.Category, item.Price);
        }
    }

    public List<Product> GetAll()
    {
        lock (_lock)
        {
            return _products.ToList();
        }
    }

    public List<string> GetCategories()
    {
        lock (_lock)
        {
            return _products
                .Select(p => p.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }
    }

    public Product? GetById(int id)
    {
        lock (_lock)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }

    public Product Add(string name, string category, decimal price)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? "Other" : category.Trim(),
            Price = Math.Round(price, 2)
        };

        lock (_lock)
        {
            _products.Add(product);
        }

        return product;
    }

    public Product? Remove(int id)
    {
        lock (_lock)
        {
            var match = _products.FirstOrDefault(p => p.Id == id);
            if (match != null)
            {
                _products.Remove(match);
            }

            return match;
        }
    }
}
