using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookstoreCatalog.Mvc.Controllers;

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
        var booksNoTracking = await _context.Books
            .AsNoTracking()
            .ToListAsync();

        var firstBook = await _context.Books.FirstOrDefaultAsync();
        var trackingEntry = firstBook != null
            ? _context.Entry(firstBook).State.ToString()
            : "N/A";

        var vm = new DataHealthViewModel
        {
            AppName = _settings.AppName,
            SupportEmail = _settings.SupportEmail,
            SeedDataEnabled = _settings.EnableSeedData,
            LowStockThreshold = _settings.LowStockThreshold,

            TotalBooks = await _context.Books.CountAsync(),
            TotalGenres = await _context.Genres.CountAsync(),
            TotalSales = await _context.Sales.CountAsync(),

            LowStockCount = await _context.Books
                .CountAsync(b => b.Stock > 0 && b.Stock <= _settings.LowStockThreshold),
            OutOfStockCount = await _context.Books
                .CountAsync(b => b.Stock <= 0),

            NoTrackingDemoResult =
                $"AsNoTracking: đọc {booksNoTracking.Count} sách — " +
                $"EF Core KHÔNG theo dõi thay đổi, tiết kiệm bộ nhớ.",

            TrackingDemoResult =
                $"Tracking: đọc sách \"{firstBook?.Title}\" — " +
                $"Entity state = {trackingEntry} — EF Core đang theo dõi để SaveChanges.",

            TransactionStatus =
                "Transaction pattern: tạo Sale → thêm SaleItem → trừ Book.Stock. " +
                "Nếu bất kỳ bước nào lỗi thì RollbackAsync(), toàn bộ không được lưu."
        };

        return View(vm);
    }
}
