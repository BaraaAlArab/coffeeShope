using CoffeeShope.Mvc.Services;
using CoffeeShope.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

public class ItemCollectionController : Controller
{
    private readonly ItemCollectionService _items;

    public ItemCollectionController(ItemCollectionService items)
    {
        _items = items;
    }

    public IActionResult Index()
    {
        return View(BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(ItemCollectionViewModel model)
    {
        var item = _items.Add(model.Input);
        TempData["Message"] = item.Type == "null"
            ? "A null value has been added to the collection."
            : $"Item '{item.Value}' has been added as {item.Type}.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var removed = _items.Remove(id);
        TempData["Message"] = removed != null
            ? "Item has been removed from the collection."
            : "Item not found.";

        return RedirectToAction(nameof(Index));
    }

    private ItemCollectionViewModel BuildViewModel()
    {
        return new ItemCollectionViewModel
        {
            Items = _items.GetAll()
        };
    }
}
