using Microsoft.AspNetCore.Mvc;
using BookstoreCatalog.Mvc.Services;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Controllers;

public class SalesController : Controller
{
    private readonly ISaleService _saleService;

    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }

    public async Task<IActionResult> Index()
    {
        var history = await _saleService.GetSaleHistoryAsync();
        return View(history);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var availableBooks = await _saleService.GetAvailableBooksAsync();
        var model = new SaleCreateViewModel
        {
            AvailableBooks = availableBooks,
            Quantity = 1
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableBooks = await _saleService.GetAvailableBooksAsync();
            return View(model);
        }

        var (success, message) = await _saleService.CreateSaleAsync(model);

        if (success)
        {
            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
        else
        {
            ModelState.AddModelError("", message);
            model.AvailableBooks = await _saleService.GetAvailableBooksAsync();
            return View(model);
        }
    }
}
