using System.Diagnostics;
using CoffeeShope.Pos.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Pos.Controllers;

public class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
