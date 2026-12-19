using CoffeeShope.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShope.Mvc.Controllers;

public class ArrayListDemoController : Controller
{
    private readonly ArrayListDemoService _demo;

    public ArrayListDemoController(ArrayListDemoService demo)
    {
        _demo = demo;
    }

    public IActionResult Index()
    {
        return View(_demo.Run());
    }
}
