namespace BookstoreCatalog.Mvc.Models;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Relationship: One Genre → Many Books
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
