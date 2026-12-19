using CoffeeShope.Pos.Models;

namespace CoffeeShope.Pos.ViewModels;

public class OrderHistoryViewModel
{
    public List<Order> Orders { get; set; } = new();
    public int TodayOrderCount { get; set; }
    public decimal TodaySales { get; set; }
    public decimal AllTimeSales { get; set; }
}
