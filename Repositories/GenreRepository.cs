using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly AppDbContext _context;

    public GenreRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Genre>> GetAllWithBooksReadOnlyAsync()
        => _context.Genres
            .Include(g => g.Books)
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .ToListAsync();

    public Task<Genre?> GetByIdAsync(int id)
        => _context.Genres
            .Include(g => g.Books)
            .FirstOrDefaultAsync(g => g.Id == id);
}
