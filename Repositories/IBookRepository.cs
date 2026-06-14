using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllReadOnlyAsync();

    Task<Book?> GetByIdAsync(int id);

    Task<List<Book>> FilterAsync(int? genreId, decimal? minPrice, decimal? maxPrice);

    Task AddAsync(Book book);
    Task SaveChangesAsync();
}
