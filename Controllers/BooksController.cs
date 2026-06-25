using Microsoft.AspNetCore.Mvc;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IBookService bookService, ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    // GET /Books
    public async Task<IActionResult> Index()
    {
        var books = await _bookService.GetActiveListAsync();
        return View(books);
    }

    // GET /Books/Detail/{id}
    public async Task<IActionResult> Detail(int id)
    {
        var book = await _bookService.GetDetailAsync(id);
        if (book == null)
        {
            _logger.LogWarning("Book not found. BookId={BookId}", id);
            return NotFound();
        }
        return View(book);
    }

    // GET /Books/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new BookCreateViewModel
        {
            Genres = await _bookService.GetGenresForSelectAsync()
        };
        return View(model);
    }

    // POST /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Genres = await _bookService.GetGenresForSelectAsync();
            return View(model);
        }

        var (success, error) = await _bookService.CreateAsync(model);
        if (!success)
        {
            ModelState.AddModelError(nameof(model.BookCode), error);
            model.Genres = await _bookService.GetGenresForSelectAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = $"Đã thêm sách \"{model.Title}\" thành công!";
        return RedirectToAction(nameof(Index));
    }

    // GET /Books/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _bookService.GetForEditAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST /Books/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookEditViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var (success, error) = await _bookService.EditAsync(id, model);
        TempData["SuccessMessage"] = success ? "Sửa thành công" : "LỖI: " + error;
        if (success) return RedirectToAction(nameof(Index));

        model.Genres = await _bookService.GetGenresForSelectAsync();
        return View(model);
}

    // GET /Books/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _bookService.GetForDeleteAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST /Books/Delete/{id} — soft delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _bookService.SoftDeleteAsync(id);
        if (!result) return NotFound();

        TempData["SuccessMessage"] = "Đã xóa sách (có thể khôi phục trong Trash).";
        return RedirectToAction(nameof(Index));
    }

    // GET /Books/Trash
    public async Task<IActionResult> Trash()
    {
        var books = await _bookService.GetTrashAsync();
        return View(books);
    }

    // POST /Books/Restore/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _bookService.RestoreAsync(id);
        if (!result) return NotFound();

        TempData["SuccessMessage"] = "Đã khôi phục sách thành công!";
        return RedirectToAction(nameof(Trash));
    }

    // GET /Books/Search?keyword=...&stockStatus=... — Feature 1
    [HttpGet]
    public async Task<IActionResult> Search(string? keyword, string? stockStatus)
    {
        var result = await _bookService.SearchAsync(keyword, stockStatus);
        return View(result);
    }

    // GET /Books/AdjustStock/{id} — Feature 2
    [HttpGet]
    public async Task<IActionResult> AdjustStock(int id)
    {
        var model = await _bookService.GetForAdjustStockAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    // POST /Books/AdjustStock/{id} — Feature 2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(int id, BookAdjustStockViewModel model)
    {
        var (success, error) = await _bookService.AdjustStockAsync(id, model);
        if (!success)
        {
            ModelState.AddModelError("", error);
            var current = await _bookService.GetForAdjustStockAsync(id);
            model.CurrentStock = current?.CurrentStock ?? 0;
            model.Title = current?.Title ?? "";
            model.BookCode = current?.BookCode ?? "";
            return View(model);
        }

        TempData["SuccessMessage"] = "Đã điều chỉnh tồn kho thành công!";
        return RedirectToAction(nameof(Index));
    }
}
