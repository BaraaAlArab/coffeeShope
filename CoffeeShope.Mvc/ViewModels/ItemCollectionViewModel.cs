using CoffeeShope.Mvc.Models;

namespace CoffeeShope.Mvc.ViewModels;

public class ItemCollectionViewModel
{
    public List<CollectionItem> Items { get; set; } = new();

    /// <summary>
    /// Raw text entered by the user. Leave empty to add a null value.
    /// </summary>
    public string? Input { get; set; }
}
