using CoffeeShope.Mvc.Services;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

public class OrdersController : Controller
{
    private readonly OrderService _orders;

    public OrdersController(OrderService orders)
    {
        _orders = orders;
    }

    public IActionResult Index()
    {
        return View(BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(OrdersViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.NewOrderName))
        {
            ModelState.AddModelError(nameof(model.NewOrderName), "Order name is required.");
        }

        if (!ModelState.IsValid)
        {
            model.Orders = _orders.GetAll();
            return View("Index", model);
        }

        var order = _orders.Add(model.NewOrderName);
        TempData["Message"] = $"Order '{order.Name}' has been added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var removed = _orders.Remove(id);
        TempData["Message"] = removed != null
            ? $"Order '{removed.Name}' has been removed."
            : "Order not found.";

        return RedirectToAction(nameof(Index));
    }

    private OrdersViewModel BuildViewModel()
    {
        return new OrdersViewModel
        {
            Orders = _orders.GetAll()
        };
    }
}
