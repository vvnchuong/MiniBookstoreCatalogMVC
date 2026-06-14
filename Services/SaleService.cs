using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.Repositories;
using BookstoreCatalog.Mvc.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookstoreCatalog.Mvc.Services;

public interface ISaleService
{
    Task<List<BookListItemViewModel>> GetAvailableBooksAsync();
    Task<(bool Success, string Message)> CreateSaleAsync(SaleCreateViewModel model);
    Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync();
}

public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepo;
    private readonly IBookRepository _bookRepo;
    private readonly AppDbContext _context;

    public SaleService(
        ISaleRepository saleRepo,
        IBookRepository bookRepo,
        AppDbContext context)
    {
        _saleRepo = saleRepo;
        _bookRepo = bookRepo;
        _context = context;
    }

    public async Task<List<BookListItemViewModel>> GetAvailableBooksAsync()
    {
        var books = await _bookRepo.GetAllReadOnlyAsync();
        return books
            .Where(b => b.Stock > 0)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id,
                BookCode = b.BookCode,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                Stock = b.Stock
            }).ToList();
    }

    public async Task<(bool Success, string Message)> CreateSaleAsync(SaleCreateViewModel model)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var book = await _bookRepo.GetByIdAsync(model.BookId);
            if (book == null)
                throw new Exception($"Không tìm thấy sách có Id = {model.BookId}.");

            if (book.Stock < model.Quantity)
                throw new Exception(
                    $"Không đủ tồn kho. Yêu cầu {model.Quantity} cuốn, " +
                    $"hiện chỉ còn {book.Stock} cuốn \"{book.Title}\".");
            var sale = new Sale
            {
                SaleCode = $"SALE-{DateTime.Now:yyyyMMddHHmmss}",
                CreatedAt = DateTime.Now,
                CustomerName = model.CustomerName,
                TotalAmount = book.Price * model.Quantity,
                Note = model.Note
            };
            await _saleRepo.AddAsync(sale);
            await _context.SaveChangesAsync();

            var saleItem = new SaleItem
            {
                SaleId = sale.Id,
                BookId = book.Id,
                Quantity = model.Quantity,
                UnitPrice = book.Price
            };
            await _context.SaleItems.AddAsync(saleItem);

            book.Stock -= model.Quantity;
            book.LastUpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return (true, $"Bán thành công {model.Quantity} cuốn \"{book.Title}\" " +
                          $"cho khách \"{model.CustomerName}\". Mã giao dịch: {sale.SaleCode}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, ex.Message);
        }
    }

    public async Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync()
    {
        var sales = await _saleRepo.GetAllWithItemsReadOnlyAsync();
        return sales.Select(s => new SaleHistoryViewModel
        {
            Id = s.Id,
            SaleCode = s.SaleCode,
            CreatedAt = s.CreatedAt,
            CustomerName = s.CustomerName,
            TotalAmount = s.TotalAmount,
            ItemCount = s.SaleItems.Sum(si => si.Quantity)
        }).ToList();
    }
}
