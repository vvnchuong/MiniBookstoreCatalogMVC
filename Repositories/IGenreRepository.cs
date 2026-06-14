using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Repositories;

public interface IGenreRepository
{
    Task<List<Genre>> GetAllWithBooksReadOnlyAsync();
    Task<Genre?> GetByIdAsync(int id);
}
