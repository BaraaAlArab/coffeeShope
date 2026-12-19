using System.Globalization;
using CoffeeShope.Mvc.Models;

namespace CoffeeShope.Mvc.Services;

/// <summary>
/// In-memory heterogeneous collection, mirroring the console app's ArrayList demo.
/// Input is converted to int, double, bool, null (empty), or kept as a string.
/// </summary>
public class ItemCollectionService
{
    private readonly List<CollectionItem> _items = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _items.Count;
            }
        }
    }

    public List<CollectionItem> GetAll()
    {
        lock (_lock)
        {
            return _items.ToList();
        }
    }

    public CollectionItem Add(string? input)
    {
        string type;
        string? value;

        if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
        {
            type = "int";
            value = intValue.ToString(CultureInfo.InvariantCulture);
        }
        else if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double doubleValue))
        {
            type = "double";
            value = doubleValue.ToString(CultureInfo.InvariantCulture);
        }
        else if (bool.TryParse(input, out bool boolValue))
        {
            type = "bool";
            value = boolValue.ToString();
        }
        else if (string.IsNullOrEmpty(input))
        {
            type = "null";
            value = null;
        }
        else
        {
            type = "string";
            value = input;
        }

        var item = new CollectionItem
        {
            Id = _nextId++,
            Type = type,
            Value = value
        };

        lock (_lock)
        {
            _items.Add(item);
        }

        return item;
    }

    public CollectionItem? Remove(int id)
    {
        lock (_lock)
        {
            var match = _items.FirstOrDefault(i => i.Id == id);
            if (match != null)
            {
                _items.Remove(match);
            }

            return match;
        }
    }
}
