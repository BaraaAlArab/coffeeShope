using CoffeeShope.Pos.Helpers;
using CoffeeShope.Pos.Services;
using CoffeeShope.Pos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Pos.Controllers;

public class PosController : Controller
{
    private readonly ProductService _products;
    private readonly CartService _cart;
    private readonly OrderService _orders;

    public PosController(ProductService products, CartService cart, OrderService orders)
    {
        _products = products;
        _cart = cart;
        _orders = orders;
    }

    public IActionResult Index(string? category)
    {
        var all = _products.GetAll();
        var categories = _products.GetCategories();
        var selected = string.IsNullOrWhiteSpace(category)
            ? null
            : categories.FirstOrDefault(c => c.Equals(category, StringComparison.OrdinalIgnoreCase));

        var products = selected == null
            ? all
            : all.Where(p => p.Category.Equals(selected, StringComparison.OrdinalIgnoreCase)).ToList();

        var model = new PosViewModel
        {
            Products = products,
            Cart = _cart.GetCart(),
            Categories = categories,
            SelectedCategory = selected
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToCart(int productId, string? category)
    {
        var product = _products.GetById(productId);
        if (product == null)
        {
            TempData["Error"] = "Product not found.";
        }
        else
        {
            _cart.Add(product);
        }

        return RedirectToAction(nameof(Index), new { category });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Increase(int productId, string? category)
    {
        _cart.Increase(productId);
        return RedirectToAction(nameof(Index), new { category });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Decrease(int productId, string? category)
    {
        _cart.Decrease(productId);
        return RedirectToAction(nameof(Index), new { category });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId, string? category)
    {
        _cart.Remove(productId);
        return RedirectToAction(nameof(Index), new { category });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearCart()
    {
        _cart.Clear();
        TempData["Message"] = "Cart cleared.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        var cart = _cart.GetCart();
        if (cart.IsEmpty)
        {
            TempData["Error"] = "Cart is empty. Add a product first.";
            return RedirectToAction(nameof(Index));
        }

        return View(new CheckoutViewModel
        {
            Cart = cart,
            PaymentMethod = "Cash"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout(CheckoutViewModel model)
    {
        var cart = _cart.GetCart();
        if (cart.IsEmpty)
        {
            TempData["Error"] = "Cart is empty. Add a product first.";
            return RedirectToAction(nameof(Index));
        }

        model.Cart = cart;
        string method = model.PaymentMethod == "Card" || model.PaymentMethod == "Cash"
            ? model.PaymentMethod
            : string.Empty;

        if (method.Length == 0)
        {
            ModelState.AddModelError(nameof(model.PaymentMethod), "Choose a payment method.");
        }

        if (method == "Card")
        {
            ModelState.Remove(nameof(model.AmountPaid));
        }
        else if (method == "Cash")
        {
            if (!model.AmountPaid.HasValue)
            {
                ModelState.AddModelError(nameof(model.AmountPaid), "Enter the amount of cash received.");
            }
            else if (model.AmountPaid.Value < cart.Total)
            {
                ModelState.AddModelError(nameof(model.AmountPaid), $"Amount paid must be at least {Money.Format(cart.Total)}.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        decimal amountPaid = method == "Cash" ? Math.Round(model.AmountPaid!.Value, 2) : cart.Total;
        var order = _orders.CreateOrder(cart, method, amountPaid);
        _cart.Clear();

        TempData["Message"] = $"Sale #{order.Id} completed.";
        return RedirectToAction("Receipt", "Orders", new { id = order.Id });
    }
}
