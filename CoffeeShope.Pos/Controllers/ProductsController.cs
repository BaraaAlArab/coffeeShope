using CoffeeShope.Pos.Services;
using CoffeeShope.Pos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Pos.Controllers;

public class ProductsController : Controller
{
    private readonly ProductService _products;
    private readonly CartService _cart;

    public ProductsController(ProductService products, CartService cart)
    {
        _products = products;
        _cart = cart;
    }

    public IActionResult Index()
    {
        return View(BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(ProductsViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.NewName))
        {
            ModelState.AddModelError(nameof(model.NewName), "Product name is required.");
        }

        if (string.IsNullOrWhiteSpace(model.NewCategory))
        {
            ModelState.AddModelError(nameof(model.NewCategory), "Category is required.");
        }

        if (!ModelState.IsValid)
        {
            model.Products = _products.GetAll();
            return View("Index", model);
        }

        var product = _products.Add(model.NewName, model.NewCategory, model.NewPrice!.Value);
        TempData["Message"] = $"Product '{product.Name}' has been added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var removed = _products.Remove(id);
        if (removed != null)
        {
            _cart.Remove(id);
            TempData["Message"] = $"Product '{removed.Name}' has been removed.";
        }
        else
        {
            TempData["Error"] = "Product not found.";
        }

        return RedirectToAction(nameof(Index));
    }

    private ProductsViewModel BuildViewModel()
    {
        return new ProductsViewModel
        {
            Products = _products.GetAll(),
            NewCategory = "Hot Coffee"
        };
    }
}
