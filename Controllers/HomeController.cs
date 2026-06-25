using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AppDbContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var vm = new DashboardViewModel
        {
            TotalBooks = await _context.Books.IgnoreQueryFilters().CountAsync(),
            ActiveBooks = await _context.Books.CountAsync(),
            DeletedBooks = await _context.Books.IgnoreQueryFilters().CountAsync(b => b.IsDeleted),
            LowStockBooks = await _context.Books.CountAsync(b => b.Stock > 0 && b.Stock <= 5),
            OutOfStockBooks = await _context.Books.CountAsync(b => b.Stock <= 0),
            TotalSales = await _context.Sales.CountAsync(),
            TodaySales = await _context.Sales.CountAsync(s => s.CreatedAt >= today),
            TotalGenres = await _context.Genres.CountAsync()
        };

        return View(vm);
    }

    public IActionResult Error() => View();

    public new IActionResult StatusCode(int code)
    {
        ViewData["StatusCode"] = code;
        return View();
    }

    public IActionResult HealthCheck() => View();
    public IActionResult ApiError() => View();
}