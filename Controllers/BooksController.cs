using Microsoft.AspNetCore.Mvc;
using BookstoreCatalog.Mvc.Services;

namespace BookstoreCatalog.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET /Books
    public async Task<IActionResult> Index()
    {
        var books = await _bookService.GetBookListAsync();
        return View(books);
    }

    // GET /Books/Detail/{id}
    public async Task<IActionResult> Detail(int id)
    {
        var book = await _bookService.GetBookDetailAsync(id);
        if (book == null) return NotFound();
        return View(book);
    }

    // GET /Books/Filter?genreId=1&minPrice=50000&maxPrice=200000 — Feature 2
    public async Task<IActionResult> Filter(int? genreId, decimal? minPrice, decimal? maxPrice)
    {
        var result = await _bookService.FilterBooksAsync(genreId, minPrice, maxPrice);
        return View(result);
    }
}
