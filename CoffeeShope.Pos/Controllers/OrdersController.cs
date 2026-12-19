using CoffeeShope.Pos.Services;
using CoffeeShope.Pos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Pos.Controllers;

public class OrdersController : Controller
{
    private readonly OrderService _orders;

    public OrdersController(OrderService orders)
    {
        _orders = orders;
    }

    public IActionResult Index()
    {
        var all = _orders.GetAll();
        var today = DateTime.Today;
        var todayOrders = all.Where(o => o.CreatedAt.Date == today).ToList();

        var model = new OrderHistoryViewModel
        {
            Orders = all,
            TodayOrderCount = todayOrders.Count,
            TodaySales = todayOrders.Sum(o => o.Total),
            AllTimeSales = all.Sum(o => o.Total)
        };

        return View(model);
    }

    public IActionResult Receipt(int id)
    {
        var order = _orders.GetById(id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }
}
