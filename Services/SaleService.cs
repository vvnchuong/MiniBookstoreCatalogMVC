using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public interface ISaleService
{
    Task<List<BookListItemViewModel>> GetAvailableBooksAsync();
    Task<(bool Success, string Message)> CreateSaleAsync(SaleCreateViewModel model);
    Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync();
}

public class SaleService : ISaleService
{
    private readonly AppDbContext _context;
    public SaleService(AppDbContext context) => _context = context;

    public async Task<List<BookListItemViewModel>> GetAvailableBooksAsync()
    {
        return await _context.Books.AsNoTracking().Where(b => b.Stock > 0)
            .Select(b => new BookListItemViewModel
            {
                Id = b.Id, BookCode = b.BookCode, Title = b.Title, Author = b.Author,
                Price = b.Price, Stock = b.Stock
            }).ToListAsync();
    }

    public async Task<(bool Success, string Message)> CreateSaleAsync(SaleCreateViewModel model)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == model.BookId);
            if (book == null) throw new Exception($"Không tìm thấy sách có Id = {model.BookId}.");

            if (book.Stock < model.Quantity)
                throw new Exception($"Không đủ tồn kho. Yêu cầu {model.Quantity} cuốn, hiện chỉ còn {book.Stock} cuốn \"{book.Title}\".");

            var sale = new Sale
            {
                SaleCode = $"SALE-{DateTime.Now:yyyyMMddHHmmss}",
                CreatedAt = DateTime.Now,
                CustomerName = model.CustomerName,
                TotalAmount = book.Price * model.Quantity,
                Note = model.Note
            };
            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            _context.SaleItems.Add(new SaleItem
            {
                SaleId = sale.Id, BookId = book.Id, Quantity = model.Quantity, UnitPrice = book.Price
            });

            book.Stock -= model.Quantity;
            book.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, $"Bán thành công {model.Quantity} cuốn \"{book.Title}\" cho khách \"{model.CustomerName}\". Mã: {sale.SaleCode}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return (false, ex.Message);
        }
    }

    public async Task<List<SaleHistoryViewModel>> GetSaleHistoryAsync()
    {
        return await _context.Sales.Include(s => s.SaleItems).AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new SaleHistoryViewModel
            {
                Id = s.Id, SaleCode = s.SaleCode, CreatedAt = s.CreatedAt,
                CustomerName = s.CustomerName, TotalAmount = s.TotalAmount,
                ItemCount = s.SaleItems.Sum(si => si.Quantity)
            }).ToListAsync();
    }
}
