using System.Diagnostics;
using CoffeeShope.Mvc.Models;
using CoffeeShope.Mvc.Services;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly OrderService _orders;
    private readonly CoffeeShopService _coffees;
    private readonly ItemCollectionService _items;

    public HomeController(OrderService orders, CoffeeShopService coffees, ItemCollectionService items)
    {
        _orders = orders;
        _coffees = coffees;
        _items = items;
    }

    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            OrderCount = _orders.Count,
            CoffeeCount = _coffees.Count,
            ItemCount = _items.Count
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
