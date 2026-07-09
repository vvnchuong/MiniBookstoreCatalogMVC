using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.ViewModels;

namespace BookstoreCatalog.Mvc.Services;

public interface IGenreService
{
    Task<List<GenreListItemViewModel>> GetGenreListAsync();
}

public class GenreService : IGenreService
{
    private readonly AppDbContext _context;
    public GenreService(AppDbContext context) => _context = context;

    public async Task<List<GenreListItemViewModel>> GetGenreListAsync()
    {
        return await _context.Genres.Include(g => g.Books).AsNoTracking().OrderBy(g => g.Name)
            .Select(g => new GenreListItemViewModel
            {
                Id = g.Id, Name = g.Name, Description = g.Description,
                BookCount = g.Books.Count, TotalStock = g.Books.Sum(b => b.Stock)
            }).ToListAsync();
    }
}
