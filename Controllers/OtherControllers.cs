using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

public class GenresController : Controller
{
    private readonly IGenreService _genreService;
    public GenresController(IGenreService genreService) => _genreService = genreService;

    public async Task<IActionResult> Index()
    {
        var genres = await _genreService.GetGenreListAsync();
        return View(genres);
    }
}

public class SalesController : Controller
{
    private readonly ISaleService _saleService;
    public SalesController(ISaleService saleService) => _saleService = saleService;

    public async Task<IActionResult> Index()
    {
        var history = await _saleService.GetSaleHistoryAsync();
        return View(history);
    }

    [Authorize(Policy = "CanAdjustStock")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var availableBooks = await _saleService.GetAvailableBooksAsync();
        return View(new SaleCreateViewModel { AvailableBooks = availableBooks, Quantity = 1 });
    }

    [Authorize(Policy = "CanAdjustStock")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableBooks = await _saleService.GetAvailableBooksAsync();
            return View(model);
        }

        var (success, message) = await _saleService.CreateSaleAsync(model);

        if (success)
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError("", message);
        model.AvailableBooks = await _saleService.GetAvailableBooksAsync();
        return View(model);
    }
}

public class DataHealthController : Controller
{
    private readonly AppDbContext _context;
    private readonly AppSettings _settings;

    public DataHealthController(AppDbContext context, IOptions<AppSettings> options)
    {
        _context = context;
        _settings = options.Value;
    }

    public async Task<IActionResult> Index()
    {
        var booksNoTracking = await _context.Books.AsNoTracking().ToListAsync();
        var firstBook = await _context.Books.FirstOrDefaultAsync();
        var trackingEntry = firstBook != null ? _context.Entry(firstBook).State.ToString() : "N/A";

        var vm = new DataHealthViewModel
        {
            AppName = _settings.AppName,
            SupportEmail = _settings.SupportEmail,
            SeedDataEnabled = _settings.EnableSeedData,
            LowStockThreshold = _settings.LowStockThreshold,
            TotalBooks = await _context.Books.CountAsync(),
            TotalGenres = await _context.Genres.CountAsync(),
            TotalSales = await _context.Sales.CountAsync(),
            LowStockCount = await _context.Books.CountAsync(b => b.Stock > 0 && b.Stock <= _settings.LowStockThreshold),
            OutOfStockCount = await _context.Books.CountAsync(b => b.Stock <= 0),
            NoTrackingDemoResult = $"AsNoTracking: đọc {booksNoTracking.Count} sách — EF Core KHÔNG theo dõi thay đổi.",
            TrackingDemoResult = $"Tracking: đọc sách \"{firstBook?.Title}\" — Entity state = {trackingEntry}.",
            TransactionStatus = "Transaction: tạo Sale → thêm SaleItem → trừ Book.Stock. Lỗi bất kỳ bước nào → Rollback."
        };

        return View(vm);
    }
}

[Authorize(Policy = "CanViewAuditLog")]
public class AuditLogsController : Controller
{
    private readonly IAuditLogService _auditLogService;
    public AuditLogsController(IAuditLogService auditLogService) => _auditLogService = auditLogService;

    public async Task<IActionResult> Index(string? userName, string? actionType, string? result, DateTime? fromDate, DateTime? toDate)
    {
        var logs = await _auditLogService.SearchAsync(userName, actionType, result, fromDate, toDate);

        return View(new AuditLogSearchViewModel
        {
            UserName = userName, Action = actionType, Result = result,
            FromDate = fromDate, ToDate = toDate, Logs = logs
        });
    }
}
