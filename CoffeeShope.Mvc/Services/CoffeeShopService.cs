using CoffeeShope.Mvc.Models;

namespace CoffeeShope.Mvc.Services;

/// <summary>
/// In-memory store for the coffee types offered by the shop.
/// </summary>
public class CoffeeShopService
{
    private readonly List<CoffeeType> _coffees = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _coffees.Count;
            }
        }
    }

    public List<CoffeeType> GetAll()
    {
        lock (_lock)
        {
            return _coffees.ToList();
        }
    }

    public CoffeeType Add(string name)
    {
        var coffee = new CoffeeType
        {
            Id = _nextId++,
            Name = name.Trim()
        };

        lock (_lock)
        {
            _coffees.Add(coffee);
        }

        return coffee;
    }

    public CoffeeType? Remove(int id)
    {
        lock (_lock)
        {
            var match = _coffees.FirstOrDefault(c => c.Id == id);
            if (match != null)
            {
                _coffees.Remove(match);
            }

            return match;
        }
    }
}
