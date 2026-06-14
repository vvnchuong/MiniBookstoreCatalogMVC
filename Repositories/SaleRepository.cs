using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Repositories;

public class SaleRepository : ISaleRepository
{
    private readonly AppDbContext _context;

    public SaleRepository(AppDbContext context)
    {
        _context = context;
    }

    // Lịch sử bán hàng — chỉ đọc, dùng AsNoTracking
    public Task<List<Sale>> GetAllWithItemsReadOnlyAsync()
        => _context.Sales
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Book)
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

    // Chi tiết giao dịch — có thể cần cập nhật nên dùng tracking
    public Task<Sale?> GetByIdWithItemsAsync(int id)
        => _context.Sales
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Book)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task AddAsync(Sale sale)
        => await _context.Sales.AddAsync(sale);

    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}
