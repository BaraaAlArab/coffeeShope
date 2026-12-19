using CoffeeShope.Mvc.Services;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

public class CoffeeShopController : Controller
{
    private readonly CoffeeShopService _coffees;

    public CoffeeShopController(CoffeeShopService coffees)
    {
        _coffees = coffees;
    }

    public IActionResult Index()
    {
        return View(BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(CoffeeShopViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.NewCoffeeName))
        {
            ModelState.AddModelError(nameof(model.NewCoffeeName), "Coffee type name is required.");
        }

        if (!ModelState.IsValid)
        {
            model.Coffees = _coffees.GetAll();
            return View("Index", model);
        }

        var coffee = _coffees.Add(model.NewCoffeeName);
        TempData["Message"] = $"Coffee type '{coffee.Name}' has been added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var removed = _coffees.Remove(id);
        TempData["Message"] = removed != null
            ? $"Coffee type '{removed.Name}' has been removed."
            : "Coffee type not found.";

        return RedirectToAction(nameof(Index));
    }

    private CoffeeShopViewModel BuildViewModel()
    {
        return new CoffeeShopViewModel
        {
            Coffees = _coffees.GetAll()
        };
    }
}
