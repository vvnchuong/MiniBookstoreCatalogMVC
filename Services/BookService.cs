using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public interface IBookService
{
    Task<List<BookListItemViewModel>> GetActiveListAsync();
    Task<BookDetailViewModel?> GetDetailAsync(int id);
    Task<BookEditViewModel?> GetForEditAsync(int id);
    Task<BookDeleteViewModel?> GetForDeleteAsync(int id);
    Task<(bool Success, string Error)> CreateAsync(BookCreateViewModel model);
    Task<(bool Success, string Error)> EditAsync(int id, BookEditViewModel model);
    Task<bool> SoftDeleteAsync(int id);
    Task<List<BookTrashItemViewModel>> GetTrashAsync();
    Task<bool> RestoreAsync(int id);
    Task<BookSearchViewModel> SearchAsync(string? keyword, string? stockStatus);
    Task<BookAdjustStockViewModel?> GetForAdjustStockAsync(int id);
    Task<(bool Success, string Error)> AdjustStockAsync(int id, BookAdjustStockViewModel model);
    Task<List<GenreSelectItemViewModel>> GetGenresForSelectAsync();
    Task<bool> UpdateImageUrlAsync(int id, string imageUrl);
    Task<BookFilterViewModel> FilterBooksAsync(int? genreId, decimal? minPrice, decimal? maxPrice);
}

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly ILogger<BookService> _logger;
    private readonly AppSettings _settings;

    public BookService(AppDbContext context, ILogger<BookService> logger, IOptions<AppSettings> options)
    {
        _context = context;
        _logger = logger;
        _settings = options.Value;
    }

    public async Task<List<BookListItemViewModel>> GetActiveListAsync()
    {
        return await _context.Books
            .Include(b => b.Genre)
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author,
                GenreName = b.Genre != null ? b.Genre.Name : "N/A",
                Price = b.Price, Stock = b.Stock, MinStock = b.MinStock, CreatedAt = b.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<BookDetailViewModel?> GetDetailAsync(int id)
    {
        var b = await _context.Books.Include(b => b.Genre).AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        if (b == null) return null;

        return new BookDetailViewModel
        {
            Id = b.Id, BookCode = b.BookCode, Isbn = b.Isbn, Title = b.Title, Author = b.Author,
            Publisher = b.Publisher, GenreName = b.Genre?.Name ?? "N/A", Price = b.Price,
            Stock = b.Stock, MinStock = b.MinStock, Description = b.Description,
            ImageUrl = b.ImageUrl,
            PublishedDate = b.PublishedDate, CreatedAt = b.CreatedAt, UpdatedAt = b.UpdatedAt
        };
    }

    public async Task<BookEditViewModel?> GetForEditAsync(int id)
    {
        var b = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        if (b == null) return null;

        return new BookEditViewModel
        {
            Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author,
            Publisher = b.Publisher, Price = b.Price, Stock = b.Stock, MinStock = b.MinStock,
            Description = b.Description, GenreId = b.GenreId,
            Genres = await GetGenresForSelectAsync()
        };
    }

    public async Task<BookDeleteViewModel?> GetForDeleteAsync(int id)
    {
        var b = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        if (b == null) return null;
        return new BookDeleteViewModel
        {
            Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author,
            PriceText = $"{b.Price:N0} VND"
        };
    }

    public async Task<(bool Success, string Error)> CreateAsync(BookCreateViewModel model)
    {
        var codeExists = await _context.Books.IgnoreQueryFilters().AnyAsync(b => b.BookCode == model.BookCode);
        if (codeExists) return (false, $"BookCode \"{model.BookCode}\" đã tồn tại.");

        var book = new Book
        {
            BookCode = model.BookCode, Title = model.Title, Author = model.Author,
            Publisher = model.Publisher, Price = model.Price, Stock = model.Stock,
            MinStock = model.MinStock, Description = model.Description, GenreId = model.GenreId,
            PublishedDate = DateTime.Now, CreatedAt = DateTime.Now, IsDeleted = false
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Book created. BookId={BookId}, BookCode={BookCode}", book.Id, book.BookCode);
        return (true, "");
    }

    public async Task<(bool Success, string Error)> EditAsync(int id, BookEditViewModel model)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return (false, "Không tìm thấy sách.");

        var codeExists = await _context.Books.IgnoreQueryFilters()
            .AnyAsync(b => b.BookCode == model.BookCode && b.Id != id);
        if (codeExists) return (false, $"BookCode \"{model.BookCode}\" đã được dùng bởi sách khác.");

        book.BookCode = model.BookCode;
        book.Title = model.Title;
        book.Author = model.Author;
        book.Publisher = model.Publisher;
        book.Price = model.Price;
        book.Stock = model.Stock;
        book.MinStock = model.MinStock;
        book.Description = model.Description;
        book.GenreId = model.GenreId;
        book.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Book updated. BookId={BookId}", id);
        return (true, "");
    }

    public async Task<bool> SoftDeleteAsync(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return false;

        book.IsDeleted = true;
        book.DeletedAt = DateTime.Now;
        book.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        _logger.LogWarning("Book soft deleted. BookId={BookId}", id);
        return true;
    }

    public async Task<List<BookTrashItemViewModel>> GetTrashAsync()
    {
        return await _context.Books.IgnoreQueryFilters().Where(b => b.IsDeleted).AsNoTracking()
            .OrderByDescending(b => b.DeletedAt)
            .Select(b => new BookTrashItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author, DeletedAt = b.DeletedAt
            }).ToListAsync();
    }

    public async Task<bool> RestoreAsync(int id)
    {
        var book = await _context.Books.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.Id == id && b.IsDeleted);
        if (book == null) return false;

        book.IsDeleted = false;
        book.DeletedAt = null;
        book.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Book restored. BookId={BookId}", id);
        return true;
    }

    public async Task<BookSearchViewModel> SearchAsync(string? keyword, string? stockStatus)
    {
        var query = _context.Books.Include(b => b.Genre).AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(kw) ||
                b.Author.ToLower().Contains(kw) ||
                b.BookCode.ToLower().Contains(kw));
        }

        if (stockStatus == "out") query = query.Where(b => b.Stock <= 0);
        else if (stockStatus == "low") query = query.Where(b => b.Stock > 0 && b.Stock <= _settings.LowStockThreshold);
        else if (stockStatus == "ok") query = query.Where(b => b.Stock > _settings.LowStockThreshold);

        var books = await query.OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author,
                GenreName = b.Genre != null ? b.Genre.Name : "N/A",
                Price = b.Price, Stock = b.Stock, MinStock = b.MinStock, CreatedAt = b.CreatedAt
            }).ToListAsync();

        return new BookSearchViewModel { Keyword = keyword, StockStatus = stockStatus, Books = books };
    }

    public async Task<BookAdjustStockViewModel?> GetForAdjustStockAsync(int id)
    {
        var b = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        if (b == null) return null;
        return new BookAdjustStockViewModel { Id = b.Id, Title = b.Title, BookCode = b.BookCode, CurrentStock = b.Stock };
    }

    public async Task<(bool Success, string Error)> AdjustStockAsync(int id, BookAdjustStockViewModel model)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return (false, "Không tìm thấy sách.");

        var newStock = book.Stock + model.Adjustment;
        if (newStock < 0) return (false, $"Không thể điều chỉnh. Tồn kho sau điều chỉnh sẽ là {newStock} (âm).");

        book.Stock = newStock;
        book.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Book stock adjusted. BookId={BookId}, Adjustment={Adj}, NewStock={Stock}",
            id, model.Adjustment, newStock);
        return (true, "");
    }

    public async Task<List<GenreSelectItemViewModel>> GetGenresForSelectAsync()
    {
        return await _context.Genres.AsNoTracking().OrderBy(g => g.Name)
            .Select(g => new GenreSelectItemViewModel { Id = g.Id, Name = g.Name }).ToListAsync();
    }

    public async Task<bool> UpdateImageUrlAsync(int id, string imageUrl)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return false;

        book.ImageUrl = imageUrl;
        book.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<BookFilterViewModel> FilterBooksAsync(int? genreId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Books.Include(b => b.Genre).AsNoTracking().AsQueryable();

        if (genreId.HasValue) query = query.Where(b => b.GenreId == genreId.Value);
        if (minPrice.HasValue) query = query.Where(b => b.Price >= minPrice.Value);
        if (maxPrice.HasValue) query = query.Where(b => b.Price <= maxPrice.Value);

        var booksRaw = await query
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author,
                GenreName = b.Genre != null ? b.Genre.Name : "N/A",
                Price = b.Price, Stock = b.Stock, MinStock = b.MinStock, CreatedAt = b.CreatedAt
            }).ToListAsync();

        var books = booksRaw.OrderBy(b => b.Price).ToList();

        var genres = await _context.Genres.Include(g => g.Books).AsNoTracking().OrderBy(g => g.Name)
            .Select(g => new GenreListItemViewModel { Id = g.Id, Name = g.Name, BookCount = g.Books.Count })
            .ToListAsync();

        return new BookFilterViewModel { GenreId = genreId, MinPrice = minPrice, MaxPrice = maxPrice, Books = books, Genres = genres };
    }
}
