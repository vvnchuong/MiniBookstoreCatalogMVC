using Microsoft.AspNetCore.Mvc;

namespace BookstoreCatalog.Mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}