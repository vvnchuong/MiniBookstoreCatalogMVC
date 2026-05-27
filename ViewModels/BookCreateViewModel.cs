using System.ComponentModel.DataAnnotations;

namespace BookstoreCatalog.Mvc.ViewModels;

public class BookCreateViewModel
{
    [Required(ErrorMessage = "Tên sách không được để trống")]
    [StringLength(200, ErrorMessage = "Tên sách không được vượt quá 200 ký tự")]
    [Display(Name = "Tên sách")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Tác giả không được để trống")]
    [StringLength(100, ErrorMessage = "Tên tác giả không được vượt quá 100 ký tự")]
    [Display(Name = "Tác giả")]
    public string Author { get; set; } = "";

    [Required(ErrorMessage = "Thể loại không được để trống")]
    [Display(Name = "Thể loại")]
    public string Genre { get; set; } = "";

    [Required(ErrorMessage = "Nhà xuất bản không được để trống")]
    [Display(Name = "Nhà xuất bản")]
    public string Publisher { get; set; } = "";

    [Range(1000, 10000000, ErrorMessage = "Giá bán phải từ 1.000 đến 10.000.000 VND")]
    [Display(Name = "Giá bán (VND)")]
    public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Số lượng phải từ 0 đến 10.000")]
    [Display(Name = "Số lượng tồn kho")]
    public int Quantity { get; set; }

    [Range(0, 1000, ErrorMessage = "Mức tồn tối thiểu phải từ 0 đến 1.000")]
    [Display(Name = "Mức tồn tối thiểu")]
    public int MinStock { get; set; }
}
