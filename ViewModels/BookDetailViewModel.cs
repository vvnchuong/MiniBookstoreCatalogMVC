namespace BookstoreCatalog.Mvc.ViewModels;

public class BookDetailViewModel
{
    public int Id { get; set; }

    public string Isbn { get; set; } = "";

    public string Title { get; set; } = "";

    public string Author { get; set; } = "";

    public string Genre { get; set; } = "";

    public string Publisher { get; set; } = "";

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public int MinStock { get; set; }

    public DateTime PublishedDate { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public string PriceText => $"{Price:N0} VND";

    public decimal InventoryValue => Price * Quantity;

    public string InventoryValueText => $"{InventoryValue:N0} VND";

    public string PublishedDateText => PublishedDate.ToString("dd/MM/yyyy");

    public string LastUpdatedText => LastUpdatedAt.ToString("dd/MM/yyyy HH:mm");

    public string StockStatus
    {
        get
        {
            if (Quantity <= 0)
                return "Hết hàng";

            if (Quantity <= MinStock)
                return "Cần nhập thêm";

            if (Quantity >= 30)
                return "Tồn kho cao";

            return "Còn hàng";
        }
    }

    public string RestockSuggestion
    {
        get
        {
            if (Quantity <= 0)
                return "Sách đã hết. Cần đặt nhập ngay từ nhà xuất bản.";

            if (Quantity <= MinStock)
                return $"Sách sắp hết. Tồn kho hiện còn {Quantity} cuốn, mức tối thiểu là {MinStock} cuốn.";

            return "Tồn kho đang ổn định. Chưa cần nhập thêm.";
        }
    }
}