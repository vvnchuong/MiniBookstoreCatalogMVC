using Microsoft.Extensions.Options;
using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.Repositories;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public interface IBookService
{
    Task<List<BookListItemViewModel>> GetBookListAsync();
    Task<BookDetailViewModel?> GetBookDetailAsync(int id);
    Task<BookFilterViewModel> FilterBooksAsync(int? genreId, decimal? minPrice, decimal? maxPrice);
}

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepo;
    private readonly IGenreRepository _genreRepo;
    private readonly AppSettings _settings;

    public BookService(
        IBookRepository bookRepo,
        IGenreRepository genreRepo,
        IOptions<AppSettings> options)
    {
        _bookRepo = bookRepo;
        _genreRepo = genreRepo;
        _settings = options.Value;
    }

    public async Task<List<BookListItemViewModel>> GetBookListAsync()
    {
        var books = await _bookRepo.GetAllReadOnlyAsync();
        return books.Select(b => MapToListItem(b)).ToList();
    }

    public async Task<BookDetailViewModel?> GetBookDetailAsync(int id)
    {
        var book = await _bookRepo.GetByIdAsync(id);
        if (book == null) return null;

        return new BookDetailViewModel
        {
            Id = book.Id,
            BookCode = book.BookCode,
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Publisher = book.Publisher,
            GenreName = book.Genre?.Name ?? "N/A",
            Price = book.Price,
            Stock = book.Stock,
            MinStock = book.MinStock,
            PublishedDate = book.PublishedDate,
            LastUpdatedAt = book.LastUpdatedAt,
            StockStatus = GetStockStatus(book.Stock, book.MinStock)
        };
    }

    // Feature 2: lọc theo Relationship + khoảng giá, dùng AsNoTracking
    public async Task<BookFilterViewModel> FilterBooksAsync(int? genreId, decimal? minPrice, decimal? maxPrice)
    {
        var books = await _bookRepo.FilterAsync(genreId, minPrice, maxPrice);
        var genres = await _genreRepo.GetAllWithBooksReadOnlyAsync();

        return new BookFilterViewModel
        {
            GenreId = genreId,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Books = books.Select(b => MapToListItem(b)).ToList(),
            Genres = genres.Select(g => new GenreListItemViewModel
            {
                Id = g.Id,
                Name = g.Name,
                BookCount = g.Books.Count
            }).ToList()
        };
    }

    // Feature 1: LowStockThreshold đọc từ Options — không hardcode
    private string GetStockStatus(int stock, int minStock)
    {
        if (stock <= 0) return "Hết hàng";
        if (stock <= _settings.LowStockThreshold) return "Cần nhập thêm";
        if (stock <= minStock) return "Tồn kho thấp";
        if (stock >= 30) return "Tồn kho cao";
        return "Còn hàng";
    }

    private string GetStockStatusClass(int stock, int minStock)
    {
        if (stock <= 0) return "badge badge-danger";
        if (stock <= _settings.LowStockThreshold) return "badge badge-warning";
        if (stock <= minStock) return "badge badge-warning";
        if (stock >= 30) return "badge badge-info";
        return "badge badge-success";
    }

    private BookListItemViewModel MapToListItem(Book b) => new()
    {
        Id = b.Id,
        BookCode = b.BookCode,
        Title = b.Title,
        Author = b.Author,
        GenreName = b.Genre?.Name ?? "N/A",
        Price = b.Price,
        Stock = b.Stock,
        MinStock = b.MinStock,
        StockStatus = GetStockStatus(b.Stock, b.MinStock),
        StockStatusClass = GetStockStatusClass(b.Stock, b.MinStock)
    };
}
