using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.Services;

/// <summary>
/// In-memory order history for completed POS sales.
/// </summary>
public class OrderService
{
    private readonly List<Order> _orders = new();
    private readonly object _lock = new();
    private int _nextOrderNumber = 1001;

    public Order CreateOrder(Cart cart, string paymentMethod, decimal amountPaid)
    {
        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextOrderNumber++,
                CreatedAt = DateTime.Now,
                PaymentMethod = paymentMethod,
                AmountPaid = amountPaid,
                Change = Math.Max(0, amountPaid - cart.Total),
                Lines = cart.Items.Select(i => new OrderLine
                {
                    ProductName = i.Name,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };

            _orders.Add(order);
            return order;
        }
    }

    public List<Order> GetAll()
    {
        lock (_lock)
        {
            return _orders
                .OrderByDescending(o => o.CreatedAt)
                .ThenByDescending(o => o.Id)
                .ToList();
        }
    }

    public Order? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }
    }
}
