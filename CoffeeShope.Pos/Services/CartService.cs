using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.Services;

/// <summary>
/// Holds the current POS sale in memory (one register/cart per app instance).
/// </summary>
public class CartService
{
    private readonly List<CartItem> _items = new();
    private readonly object _lock = new();

    public Cart GetCart()
    {
        lock (_lock)
        {
            return new Cart
            {
                Items = _items.Select(Clone).ToList()
            };
        }
    }

    public void Add(Product product)
    {
        lock (_lock)
        {
            var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
            if (existing != null)
            {
                existing.Quantity++;
                return;
            }

            _items.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                UnitPrice = product.Price,
                Quantity = 1
            });
        }
    }

    public void Increase(int productId)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantity++;
            }
        }
    }

    public void Decrease(int productId)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
            {
                return;
            }

            if (item.Quantity > 1)
            {
                item.Quantity--;
            }
            else
            {
                _items.Remove(item);
            }
        }
    }

    public void Remove(int productId)
    {
        lock (_lock)
        {
            _items.RemoveAll(i => i.ProductId == productId);
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _items.Clear();
        }
    }

    private static CartItem Clone(CartItem item) => new()
    {
        ProductId = item.ProductId,
        Name = item.Name,
        UnitPrice = item.UnitPrice,
        Quantity = item.Quantity
    };
}
