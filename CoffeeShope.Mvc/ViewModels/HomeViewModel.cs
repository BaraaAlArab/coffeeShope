namespace CoffeeShope.Mvc.ViewModels;

public class HomeViewModel
{
    public int OrderCount { get; set; }
    public int CoffeeCount { get; set; }
    public int ItemCount { get; set; }
    public int SaleCount { get; set; }
    public int TodaySaleCount { get; set; }
    public decimal TodaySales { get; set; }
}
