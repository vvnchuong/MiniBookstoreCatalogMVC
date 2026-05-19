namespace BookstoreCatalog.Mvc.ViewModels;

public class BookStatsViewModel
{
    public int TotalBooks { get; set; }

    public int TotalQuantity { get; set; }

    public decimal TotalInventoryValue { get; set; }

    public int OutOfStockCount { get; set; }

    public int NeedReorderCount { get; set; }

    public int HighStockCount { get; set; }

    public string TotalInventoryValueText => $"{TotalInventoryValue:N0} VND";

    public Dictionary<string, int> BooksByGenre { get; set; } = new();
}