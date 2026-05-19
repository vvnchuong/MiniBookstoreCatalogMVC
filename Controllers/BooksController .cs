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

        var viewModels = books.Select(b => new BookListItemViewModel
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            Author = b.Author,
            Genre = b.Genre,
            Price = b.Price,
            Quantity = b.Quantity,
            MinStock = b.MinStock
        }).ToList();

        return View(viewModels);
    }

    // GET /Books/Detail/{id}
    public IActionResult Detail(int id)
    {
        var book = _bookService.GetById(id);

        if (book == null)
        {
            return NotFound();
        }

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

    // GET /Books/Welcome
    public IActionResult Welcome()
    {
        return Content("Chào mừng đến với Bookstore Catalog! " +
                       "Hệ thống quản lý hàng tồn kho sách cho cửa hàng sách.");
    }

    // GET /Books/BookJson
    public IActionResult BookJson()
    {
        var book = _bookService.GetById(1);
        return Json(book);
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
}