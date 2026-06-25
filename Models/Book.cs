using System.ComponentModel.DataAnnotations;

namespace BookstoreCatalog.Mvc.Models;

public class Book
{
    public int Id { get; set; }

    // Mã định danh nghiệp vụ duy nhất
    public string BookCode { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public string? Description { get; set; }
    public DateTime PublishedDate { get; set; }

    // Audit fields
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Soft delete fields
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    // Concurrency
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // FK → Genre
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
