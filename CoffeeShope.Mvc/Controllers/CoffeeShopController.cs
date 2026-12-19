using CoffeeShope.Data;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

/// <summary>
/// Manages the shared product catalog. Products added or removed here are written
/// to the shared SQLite database and appear in the WPF POS program automatically.
/// </summary>
public class CoffeeShopController : Controller
{
    private readonly CoffeeShopeRepository _repository;

    public CoffeeShopController(CoffeeShopeRepository repository)
    {
        _repository = repository;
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

        if (string.IsNullOrWhiteSpace(model.NewCategory))
        {
            ModelState.AddModelError(nameof(model.NewCategory), "Category is required.");
        }

        if (!ModelState.IsValid)
        {
            model.Coffees = _repository.GetProducts();
            return View("Index", model);
        }

        var product = _repository.AddProduct(model.NewCoffeeName, model.NewCategory, model.NewCoffeePrice!.Value);
        TempData["Message"] = $"Product '{product.Name}' added to the shared catalog. It is now available in the POS.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var product = _repository.GetProduct(id);
        var removed = product != null && _repository.RemoveProduct(id);

        TempData["Message"] = removed
            ? $"Product '{product!.Name}' removed from the shared catalog and the POS."
            : "Product not found.";

        return RedirectToAction(nameof(Index));
    }

    private CoffeeShopViewModel BuildViewModel()
    {
        return new CoffeeShopViewModel
        {
            Coffees = _repository.GetProducts(),
            NewCategory = "Hot Coffee"
        };
    }
}
