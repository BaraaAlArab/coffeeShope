using CoffeeShope.Mvc.Models;

namespace CoffeeShope.Mvc.Services;

/// <summary>
/// In-memory store for customer orders (singleton for the lifetime of the app).
/// </summary>
public class OrderService
{
    private readonly List<Order> _orders = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _orders.Count;
            }
        }
    }

    public List<Order> GetAll()
    {
        lock (_lock)
        {
            return _orders.ToList();
        }
    }

    public Order Add(string name)
    {
        var order = new Order
        {
            Id = _nextId++,
            Name = name.Trim(),
            CreatedAt = DateTime.Now
        };

        lock (_lock)
        {
            _orders.Add(order);
        }

        return order;
    }

    public Order? Remove(int id)
    {
        lock (_lock)
        {
            var match = _orders.FirstOrDefault(o => o.Id == id);
            if (match != null)
            {
                _orders.Remove(match);
            }

            return match;
        }
    }
}
