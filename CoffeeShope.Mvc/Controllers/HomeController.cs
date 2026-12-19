using System.Diagnostics;
using CoffeeShope.Data;
using CoffeeShope.Mvc.Models;
using CoffeeShope.Mvc.Services;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly OrderService _orders;
    private readonly ItemCollectionService _items;
    private readonly CoffeeShopeRepository _repository;

    public HomeController(OrderService orders, ItemCollectionService items, CoffeeShopeRepository repository)
    {
        _orders = orders;
        _items = items;
        _repository = repository;
    }

    public IActionResult Index()
    {
        var sales = _repository.GetSales();
        var today = DateTime.Today;
        var todaySales = sales.Where(s => s.CreatedAt.Date == today).ToList();

        var model = new HomeViewModel
        {
            OrderCount = _orders.Count,
            CoffeeCount = _repository.GetProducts().Count,
            ItemCount = _items.Count,
            SaleCount = sales.Count,
            TodaySaleCount = todaySales.Count,
            TodaySales = todaySales.Sum(s => s.Total)
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
