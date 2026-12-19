using CoffeeShope.Data.Models;

namespace CoffeeShope.Mvc.ViewModels;

public class SalesViewModel
{
    public List<Sale> Sales { get; set; } = new();
    public int TodayCount { get; set; }
    public decimal TodayTotal { get; set; }
    public decimal AllTimeTotal { get; set; }
}
