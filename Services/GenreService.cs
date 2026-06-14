using BookstoreCatalog.Mvc.Repositories;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public interface IGenreService
{
    Task<List<GenreListItemViewModel>> GetGenreListAsync();
}

public class GenreService : IGenreService
{
    private readonly IGenreRepository _genreRepo;

    public GenreService(IGenreRepository genreRepo)
    {
        _genreRepo = genreRepo;
    }

    public async Task<List<GenreListItemViewModel>> GetGenreListAsync()
    {
        var genres = await _genreRepo.GetAllWithBooksReadOnlyAsync();
        return genres.Select(g => new GenreListItemViewModel
        {
            Id = g.Id,
            Name = g.Name,
            Description = g.Description,
            BookCount = g.Books.Count,
            TotalStock = g.Books.Sum(b => b.Stock)
        }).ToList();
    }
}
