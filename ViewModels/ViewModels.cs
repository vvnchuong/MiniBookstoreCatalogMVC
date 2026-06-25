using System.ComponentModel.DataAnnotations;

namespace BookstoreCatalog.Mvc.ViewModels;

// ===== LIST =====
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
    public DateTime CreatedAt { get; set; }
    public string PriceText => $"{Price:N0} VND";
    public string StockStatus => Stock <= 0 ? "Hết hàng" : Stock <= MinStock ? "Cần nhập thêm" : "Còn hàng";
    public string StockStatusClass => Stock <= 0 ? "badge badge-danger" : Stock <= MinStock ? "badge badge-warning" : "badge badge-success";
}

// ===== DETAIL =====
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
    public string? Description { get; set; }
    public DateTime PublishedDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string PriceText => $"{Price:N0} VND";
    public string StockStatus => Stock <= 0 ? "Hết hàng" : Stock <= MinStock ? "Cần nhập thêm" : "Còn hàng";
    public string CreatedAtText => CreatedAt.ToString("dd/MM/yyyy HH:mm");
    public string UpdatedAtText => UpdatedAt?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa cập nhật";
}

// ===== CREATE =====
public class BookCreateViewModel
{
    [Required(ErrorMessage = "Mã sách không được để trống")]
    [RegularExpression(@"^[A-Z0-9\-]+$", ErrorMessage = "BookCode chỉ gồm chữ in hoa, số và dấu -")]
    [StringLength(20, ErrorMessage = "Mã sách tối đa 20 ký tự")]
    [Display(Name = "Mã sách (BookCode)")]
    public string BookCode { get; set; } = "";

    [Required(ErrorMessage = "Tên sách không được để trống")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên sách từ 3 đến 200 ký tự")]
    [Display(Name = "Tên sách")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Tác giả không được để trống")]
    [StringLength(100, ErrorMessage = "Tên tác giả tối đa 100 ký tự")]
    [Display(Name = "Tác giả")]
    public string Author { get; set; } = "";

    [Required(ErrorMessage = "Nhà xuất bản không được để trống")]
    [StringLength(150)]
    [Display(Name = "Nhà xuất bản")]
    public string Publisher { get; set; } = "";

    [Range(1000, 10000000, ErrorMessage = "Giá phải từ 1.000 đến 10.000.000 VND")]
    [Display(Name = "Giá bán (VND)")]
    public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Tồn kho từ 0 đến 10.000")]
    [Display(Name = "Tồn kho")]
    public int Stock { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Mức tồn tối thiểu")]
    public int MinStock { get; set; } = 5;

    [StringLength(500)]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn thể loại")]
    [Display(Name = "Thể loại")]
    public int GenreId { get; set; }

    // Dùng để render dropdown
    public List<GenreSelectItemViewModel> Genres { get; set; } = new();
}

// ===== EDIT =====
public class BookEditViewModel : BookCreateViewModel
{
    public int Id { get; set; }
    public string? RowVersion { get; set; }  // thêm dấu ?
}

// ===== DELETE CONFIRMATION =====
public class BookDeleteViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string PriceText { get; set; } = "";
}

// ===== TRASH =====
public class BookTrashItemViewModel
{
    public int Id { get; set; }
    public string BookCode { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public DateTime? DeletedAt { get; set; }
    public string DeletedAtText => DeletedAt?.ToString("dd/MM/yyyy HH:mm") ?? "N/A";
}

// ===== SEARCH (Feature 1) =====
public class BookSearchViewModel
{
    public string? Keyword { get; set; }
    public string? StockStatus { get; set; }  // "low", "out", "ok"
    public List<BookListItemViewModel> Books { get; set; } = new();
}

// ===== ADJUST STOCK (Feature 2) =====
public class BookAdjustStockViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string BookCode { get; set; } = "";
    public int CurrentStock { get; set; }

    [Range(-9999, 9999, ErrorMessage = "Số lượng điều chỉnh từ -9999 đến 9999")]
    [Display(Name = "Điều chỉnh số lượng (+ thêm / - bớt)")]
    public int Adjustment { get; set; }

    public string? RowVersion { get; set; }  // thêm dấu ?
}

// ===== DASHBOARD =====
public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int ActiveBooks { get; set; }
    public int DeletedBooks { get; set; }
    public int LowStockBooks { get; set; }
    public int OutOfStockBooks { get; set; }
    public int TotalSales { get; set; }
    public int TodaySales { get; set; }
    public int TotalGenres { get; set; }
}

// ===== GENRE SELECT =====
public class GenreSelectItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class GenreListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int BookCount { get; set; }
    public int TotalStock { get; set; }
}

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

    public List<BookListItemViewModel> AvailableBooks { get; set; } = new();
}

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

public class BookFilterViewModel
{
    public int? GenreId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<BookListItemViewModel> Books { get; set; } = new();
    public List<GenreListItemViewModel> Genres { get; set; } = new();
}
