using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Repositories;

/// <summary>
/// Fake repository dùng để kiểm tra BookService mà không cần database thật.
/// Minimal Test Mindset: vì BookService nhận IBookRepository qua constructor,
/// ta có thể inject FakeBookRepository vào và kiểm tra logic.
/// </summary>
public class FakeBookRepository : IBookRepository
{
    private readonly List<Book> _data;

    public FakeBookRepository()
    {
        _data = new List<Book>
        {
            new Book { Id = 1, BookCode = "FAKE-001", Title = "Đắc Nhân Tâm", Author = "Dale Carnegie", Price = 86000, Stock = 45, MinStock = 10, GenreId = 1, Genre = new Genre { Id = 1, Name = "Kỹ năng sống" } },
            new Book { Id = 2, BookCode = "FAKE-002", Title = "Clean Code", Author = "Robert C. Martin", Price = 230000, Stock = 3, MinStock = 5, GenreId = 3, Genre = new Genre { Id = 3, Name = "Công nghệ thông tin" } },
            new Book { Id = 3, BookCode = "FAKE-003", Title = "Hết Hàng Test", Author = "Test Author", Price = 50000, Stock = 0, MinStock = 5, GenreId = 1, Genre = new Genre { Id = 1, Name = "Kỹ năng sống" } }
        };
    }

    public Task<List<Book>> GetAllReadOnlyAsync()
        => Task.FromResult(_data.ToList());

    public Task<Book?> GetByIdAsync(int id)
        => Task.FromResult(_data.FirstOrDefault(b => b.Id == id));

    public Task<List<Book>> FilterAsync(int? genreId, decimal? minPrice, decimal? maxPrice)
    {
        var result = _data.AsEnumerable();
        if (genreId.HasValue) result = result.Where(b => b.GenreId == genreId);
        if (minPrice.HasValue) result = result.Where(b => b.Price >= minPrice);
        if (maxPrice.HasValue) result = result.Where(b => b.Price <= maxPrice);
        return Task.FromResult(result.ToList());
    }

    public Task AddAsync(Book book)
    {
        book.Id = _data.Max(b => b.Id) + 1;
        _data.Add(book);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => Task.CompletedTask;
}

/*
 * === CÁCH DÙNG ĐỂ KIỂM TRA ===
 *
 * // Arrange
 * var fakeRepo = new FakeBookRepository();
 * var fakeOptions = Options.Create(new AppSettings { LowStockThreshold = 5 });
 * var service = new BookService(fakeRepo, fakeOptions);
 *
 * // Act
 * var list = await service.GetBookListAsync();
 *
 * // Assert
 * var lowStockBooks = list.Where(b => b.StockStatus == "Cần nhập thêm").ToList();
 * // Kỳ vọng: Clean Code (stock=3 < threshold=5) phải có trạng thái "Cần nhập thêm"
 * Console.WriteLine($"Sách cần nhập: {lowStockBooks.Count}"); // => 1
 */
