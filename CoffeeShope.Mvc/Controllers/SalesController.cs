using CoffeeShope.Data;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

/// <summary>
/// Shows the sales completed in the WPF POS program (shared SQLite database).
/// </summary>
public class SalesController : Controller
{
    private readonly CoffeeShopeRepository _repository;

    public SalesController(CoffeeShopeRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var sales = _repository.GetSales();
        var today = DateTime.Today;
        var todaySales = sales.Where(s => s.CreatedAt.Date == today).ToList();

        var model = new SalesViewModel
        {
            Sales = sales,
            TodayCount = todaySales.Count,
            TodayTotal = todaySales.Sum(s => s.Total),
            AllTimeTotal = sales.Sum(s => s.Total)
        };

        return View(model);
    }

    public IActionResult Receipt(int id)
    {
        var sale = _repository.GetSaleByNumber(id);
        if (sale == null)
        {
            return NotFound();
        }

        return View(sale);
    }
}
