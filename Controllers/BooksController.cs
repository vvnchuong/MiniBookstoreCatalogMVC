using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

[Authorize(Policy = "CanViewBook")]
public class BooksController : Controller
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;
    private readonly IFileUploadService _fileUploadService;
    private readonly IAuditLogService _auditLogService;

    public BooksController(
        IBookService bookService,
        ILogger<BooksController> logger,
        IFileUploadService fileUploadService,
        IAuditLogService auditLogService)
    {
        _bookService = bookService;
        _logger = logger;
        _fileUploadService = fileUploadService;
        _auditLogService = auditLogService;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _bookService.GetActiveListAsync();
        return View(books);
    }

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

    [Authorize(Policy = "CanManageBook")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new BookCreateViewModel { Genres = await _bookService.GetGenresForSelectAsync() };
        return View(model);
    }

    [Authorize(Policy = "CanManageBook")]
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

        await _auditLogService.LogAsync("CreateBook", "Book", model.BookCode, "Success");
        TempData["SuccessMessage"] = $"Đã thêm sách \"{model.Title}\" thành công!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "CanManageBook")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _bookService.GetForEditAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [Authorize(Policy = "CanManageBook")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookEditViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            model.Genres = await _bookService.GetGenresForSelectAsync();
            return View(model);
        }

        var (success, error) = await _bookService.EditAsync(id, model);
        if (!success)
        {
            ModelState.AddModelError("", error);
            model.Genres = await _bookService.GetGenresForSelectAsync();
            return View(model);
        }

        await _auditLogService.LogAsync("EditBook", "Book", id.ToString(), "Success");
        TempData["SuccessMessage"] = "Đã cập nhật sách thành công!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "CanManageBook")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _bookService.GetForDeleteAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [Authorize(Policy = "CanManageBook")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _bookService.SoftDeleteAsync(id);
        if (!result) return NotFound();

        await _auditLogService.LogAsync("SoftDeleteBook", "Book", id.ToString(), "Success");
        TempData["SuccessMessage"] = "Đã xóa sách (có thể khôi phục trong Trash).";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "CanManageBook")]
    public async Task<IActionResult> Trash()
    {
        var books = await _bookService.GetTrashAsync();
        return View(books);
    }

    [Authorize(Policy = "CanManageBook")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        var result = await _bookService.RestoreAsync(id);
        if (!result) return NotFound();

        await _auditLogService.LogAsync("RestoreBook", "Book", id.ToString(), "Success");
        TempData["SuccessMessage"] = "Đã khôi phục sách thành công!";
        return RedirectToAction(nameof(Trash));
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? keyword, string? stockStatus)
    {
        var result = await _bookService.SearchAsync(keyword, stockStatus);
        return View(result);
    }

    [Authorize(Policy = "CanAdjustStock")]
    [HttpGet]
    public async Task<IActionResult> AdjustStock(int id)
    {
        var model = await _bookService.GetForAdjustStockAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    [Authorize(Policy = "CanAdjustStock")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(int id, BookAdjustStockViewModel model)
    {
        var (success, error) = await _bookService.AdjustStockAsync(id, model);

        await _auditLogService.LogAsync("AdjustStock", "Book", id.ToString(),
            success ? "Success" : "Failed", success ? null : error);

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

    [Authorize(Policy = "CanUploadBookImage")]
    [HttpGet]
    public async Task<IActionResult> UploadImage(int id)
    {
        var book = await _bookService.GetDetailAsync(id);
        if (book == null) return NotFound();

        return View(new BookUploadImageViewModel
        {
            Id = book.Id, BookCode = book.BookCode, Title = book.Title, CurrentImageUrl = book.ImageUrl
        });
    }

    [Authorize(Policy = "CanUploadBookImage")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadImage(int id, IFormFile imageFile)
    {
        var book = await _bookService.GetDetailAsync(id);
        if (book == null) return NotFound();

        try
        {
            var newImageUrl = await _fileUploadService.SaveBookImageAsync(imageFile);

            var oldImageUrl = book.ImageUrl;
            var updated = await _bookService.UpdateImageUrlAsync(id, newImageUrl);

            if (!updated)
            {
                _fileUploadService.DeleteBookImage(newImageUrl);
                throw new InvalidOperationException("Không thể cập nhật database.");
            }

            _fileUploadService.DeleteBookImage(oldImageUrl);

            await _auditLogService.LogAsync("UploadBookImage", "Book", id.ToString(), "Success");
            TempData["SuccessMessage"] = "Đã cập nhật ảnh bìa sách!";
            return RedirectToAction(nameof(Detail), new { id });
        }
        catch (InvalidOperationException ex)
        {
            await _auditLogService.LogAsync("UploadBookImage", "Book", id.ToString(), "Failed", ex.Message);
            ModelState.AddModelError("", ex.Message);
            return View(new BookUploadImageViewModel
            {
                Id = book.Id, BookCode = book.BookCode, Title = book.Title, CurrentImageUrl = book.ImageUrl
            });
        }
    }

    public async Task<IActionResult> Filter(int? genreId, decimal? minPrice, decimal? maxPrice)
    {
        var result = await _bookService.FilterBooksAsync(genreId, minPrice, maxPrice);
        return View(result);
    }
}
