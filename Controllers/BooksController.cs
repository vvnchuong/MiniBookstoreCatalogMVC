using Microsoft.AspNetCore.Mvc;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    // GET /Books
    public IActionResult Index()
    {
        var books = _bookService.GetAll();
        var viewModels = books.Select(ToListItemViewModel).ToList();
        return View(viewModels);
    }

    // GET /Books/Detail/{id}
    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null) return NotFound();

        var viewModel = new BookDetailViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Publisher = book.Publisher,
            Price = book.Price,
            Quantity = book.Quantity,
            MinStock = book.MinStock,
            PublishedDate = book.PublishedDate,
            LastUpdatedAt = book.LastUpdatedAt
        };
        return View(viewModel);
    }

    // GET /Books/Stats
    public IActionResult Stats()
    {
        var stats = _bookService.GetStats();
        return View(stats);
    }

    // GET /Books/Search?keyword=...&genre=...&minPrice=...
    [HttpGet]
    public IActionResult Search(string? keyword, string? genre, decimal? minPrice)
    {
        var books = _bookService.Search(keyword, genre, minPrice)
            .Select(ToListItemViewModel)
            .ToList();

        var viewModel = new BookSearchViewModel
        {
            Keyword = keyword ?? "",
            Genre = genre ?? "",
            MinPrice = minPrice,
            Books = books
        };

        return View(viewModel);
    }

    // GET /Books/Create
    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new BookCreateViewModel
        {
            Quantity = 1,
            MinStock = 5
        };
        return View(viewModel);
    }

    // POST /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _bookService.Create(model);

        TempData["SuccessMessage"] = $"Đã thêm sách \"{model.Title}\" thành công!";

        return RedirectToAction(nameof(Index));
    }

    // GET /Books/Welcome
    public IActionResult Welcome()
    {
        return Content("Chào mừng đến với Mini Bookstore Catalog MVC!");
    }

    // GET /Books/BookJson
    public IActionResult BookJson()
    {
        return Json(_bookService.GetById(1));
    }

    // GET /Books/GoToList
    public IActionResult GoToList()
    {
        return RedirectToAction("Index");
    }

    // GET /Books/Force404
    public IActionResult Force404()
    {
        return NotFound();
    }

    // Helper method — tránh lặp code mapping
    private static BookListItemViewModel ToListItemViewModel(Models.Book b) => new()
    {
        Id = b.Id,
        Isbn = b.Isbn,
        Title = b.Title,
        Author = b.Author,
        Genre = b.Genre,
        Price = b.Price,
        Quantity = b.Quantity,
        MinStock = b.MinStock
    };
}
