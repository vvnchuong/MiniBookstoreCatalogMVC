namespace BookstoreCatalog.Mvc.Models;

public class Sale
{
    public int Id { get; set; }
    public string SaleCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Note { get; set; } = string.Empty;
    
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
