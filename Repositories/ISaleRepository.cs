using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Repositories;

public interface ISaleRepository
{
    Task<List<Sale>> GetAllWithItemsReadOnlyAsync();
    Task<Sale?> GetByIdWithItemsAsync(int id);
    Task AddAsync(Sale sale);
    Task SaveChangesAsync();
}
