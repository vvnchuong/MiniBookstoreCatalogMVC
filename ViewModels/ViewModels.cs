using System.ComponentModel.DataAnnotations;

namespace BookstoreCatalog.Mvc.ViewModels;

// ===== BOOK LIST =====
public class BookListItemViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string GenreName { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public string PriceText => $"{Price:N0} VND";

    public string StockStatus { get; set; } = "";
    public string StockStatusClass { get; set; } = "";
}

// ===== BOOK DETAIL =====
public class BookDetailViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string GenreName { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
    public DateTime PublishedDate { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public string PriceText => $"{Price:N0} VND";
    public string PublishedDateText => PublishedDate.ToString("dd/MM/yyyy");
    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");
    public string StockStatus { get; set; } = "";
}

// ===== GENRE LIST =====
public class GenreListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int BookCount { get; set; }
    public int TotalStock { get; set; }
}

// ===== SALE CREATE =====
public class SaleCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn sách")]
    [Display(Name = "Sách bán")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Tên khách hàng không được để trống")]
    [StringLength(100)]
    [Display(Name = "Tên khách hàng")]
    public string CustomerName { get; set; } = "";

    [Range(1, 100, ErrorMessage = "Số lượng phải từ 1 đến 100")]
    [Display(Name = "Số lượng")]
    public int Quantity { get; set; } = 1;

    [StringLength(300)]
    [Display(Name = "Ghi chú")]
    public string Note { get; set; } = "";

    // Dùng để render dropdown
    public List<BookListItemViewModel> AvailableBooks { get; set; } = new();
}

// ===== SALE HISTORY =====
public class SaleHistoryViewModel
{
    public int Id { get; set; }
    public string SaleCode { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string CustomerName { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
    public string TotalAmountText => $"{TotalAmount:N0} VND";
    public string CreatedAtText => CreatedAt.ToString("dd/MM/yyyy HH:mm");
}

// ===== BOOK FILTER (Feature 2) =====
public class BookFilterViewModel
{
    public int? GenreId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<BookListItemViewModel> Books { get; set; } = new();
    public List<GenreListItemViewModel> Genres { get; set; } = new();
}

// ===== DATA HEALTH =====
public class DataHealthViewModel
{
    public int TotalBooks { get; set; }
    public int TotalGenres { get; set; }
    public int TotalSales { get; set; }
    public int LowStockThreshold { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public string AppName { get; set; } = "";
    public string SupportEmail { get; set; } = "";
    public bool SeedDataEnabled { get; set; }
    public string TrackingDemoResult { get; set; } = "";
    public string NoTrackingDemoResult { get; set; } = "";
    public string TransactionStatus { get; set; } = "";
}
