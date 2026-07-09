using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly IAuditLogService _auditLogService;

    public HomeController(AppDbContext context, IAuditLogService auditLogService)
    {
        _context = context;
        _auditLogService = auditLogService;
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

        if (User.IsInRole("Admin"))
        {
            ViewBag.SecurityStats = await _auditLogService.GetSecurityStatsAsync();
        }

        return View(vm);
    }

    public IActionResult HealthCheck() => View();
    public IActionResult ApiError() => View();

    public IActionResult Error() => View();

    public new IActionResult StatusCode(int code)
    {
        ViewData["StatusCode"] = code;
        return View();
    }
}
