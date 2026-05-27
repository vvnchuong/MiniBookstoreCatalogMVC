using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public class BookService
{
    private readonly List<Book> _books;

    public BookService()
    {
        _books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Isbn = "978-604-01-0001-1",
                Title = "Đắc Nhân Tâm",
                Author = "Dale Carnegie",
                Genre = "Kỹ năng sống",
                Publisher = "NXB Tổng Hợp TP.HCM",
                Price = 86000,
                Quantity = 45,
                MinStock = 10,
                PublishedDate = new DateTime(2020, 3, 15),
                LastUpdatedAt = new DateTime(2025, 1, 10, 9, 30, 0)
            },
            new Book
            {
                Id = 2,
                Isbn = "978-604-01-0002-2",
                Title = "Nhà Giả Kim",
                Author = "Paulo Coelho",
                Genre = "Văn học nước ngoài",
                Publisher = "NXB Hội Nhà Văn",
                Price = 79000,
                Quantity = 8,
                MinStock = 10,
                PublishedDate = new DateTime(2019, 6, 1),
                LastUpdatedAt = new DateTime(2025, 1, 12, 14, 0, 0)
            },
            new Book
            {
                Id = 3,
                Isbn = "978-604-01-0003-3",
                Title = "Tôi Tài Giỏi, Bạn Cũng Thế!",
                Author = "Adam Khoo",
                Genre = "Kỹ năng sống",
                Publisher = "NXB Phụ Nữ",
                Price = 118000,
                Quantity = 0,
                MinStock = 5,
                PublishedDate = new DateTime(2018, 9, 20),
                LastUpdatedAt = new DateTime(2025, 1, 8, 10, 0, 0)
            },
            new Book
            {
                Id = 4,
                Isbn = "978-604-01-0004-4",
                Title = "Harry Potter và Hòn Đá Phù Thủy",
                Author = "J.K. Rowling",
                Genre = "Văn học thiếu nhi",
                Publisher = "NXB Trẻ",
                Price = 145000,
                Quantity = 32,
                MinStock = 8,
                PublishedDate = new DateTime(2017, 1, 5),
                LastUpdatedAt = new DateTime(2025, 1, 15, 8, 45, 0)
            },
            new Book
            {
                Id = 5,
                Isbn = "978-604-01-0005-5",
                Title = "Clean Code",
                Author = "Robert C. Martin",
                Genre = "Công nghệ thông tin",
                Publisher = "NXB Khoa Học Kỹ Thuật",
                Price = 230000,
                Quantity = 3,
                MinStock = 5,
                PublishedDate = new DateTime(2021, 4, 10),
                LastUpdatedAt = new DateTime(2025, 1, 14, 16, 30, 0)
            },
            new Book
            {
                Id = 6,
                Isbn = "978-604-01-0006-6",
                Title = "Sapiens: Lược Sử Loài Người",
                Author = "Yuval Noah Harari",
                Genre = "Lịch sử",
                Publisher = "NXB Tri Thức",
                Price = 189000,
                Quantity = 17,
                MinStock = 6,
                PublishedDate = new DateTime(2019, 11, 22),
                LastUpdatedAt = new DateTime(2025, 1, 11, 11, 0, 0)
            },
            new Book
            {
                Id = 7,
                Isbn = "978-604-01-0007-7",
                Title = "Dám Nghĩ Lớn",
                Author = "David J. Schwartz",
                Genre = "Kỹ năng sống",
                Publisher = "NXB Lao Động",
                Price = 95000,
                Quantity = 0,
                MinStock = 5,
                PublishedDate = new DateTime(2020, 7, 3),
                LastUpdatedAt = new DateTime(2025, 1, 9, 13, 15, 0)
            },
            new Book
            {
                Id = 8,
                Isbn = "978-604-01-0008-8",
                Title = "Design Patterns",
                Author = "Gang of Four",
                Genre = "Công nghệ thông tin",
                Publisher = "NXB Khoa Học Kỹ Thuật",
                Price = 275000,
                Quantity = 12,
                MinStock = 4,
                PublishedDate = new DateTime(2022, 2, 14),
                LastUpdatedAt = new DateTime(2025, 1, 13, 9, 0, 0)
            }
        };
    }

    public List<Book> GetAll() => _books;

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

    public List<Book> Search(string? keyword, string? genre, decimal? minPrice)
    {
        var query = _books.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(b =>
                b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                b.Isbn.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(b =>
                b.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(b => b.Price >= minPrice.Value);
        }

        return query.ToList();
    }

    public Book Create(BookCreateViewModel model)
    {
        var newId = _books.Count == 0
            ? 1
            : _books.Max(b => b.Id) + 1;

        var book = new Book
        {
            Id = newId,
            Isbn = $"978-604-NEW-{newId:000}",
            Title = model.Title,
            Author = model.Author,
            Genre = model.Genre,
            Publisher = model.Publisher,
            Price = model.Price,
            Quantity = model.Quantity,
            MinStock = model.MinStock,
            PublishedDate = DateTime.Now,
            LastUpdatedAt = DateTime.Now
        };

        _books.Add(book);
        return book;
    }

    public BookStatsViewModel GetStats()
    {
        return new BookStatsViewModel
        {
            TotalBooks = _books.Count,
            TotalQuantity = _books.Sum(b => b.Quantity),
            TotalInventoryValue = _books.Sum(b => b.Price * b.Quantity),
            OutOfStockCount = _books.Count(b => b.Quantity <= 0),
            NeedReorderCount = _books.Count(b => b.Quantity > 0 && b.Quantity <= b.MinStock),
            HighStockCount = _books.Count(b => b.Quantity >= 30),
            BooksByGenre = _books
                .GroupBy(b => b.Genre)
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }
}
