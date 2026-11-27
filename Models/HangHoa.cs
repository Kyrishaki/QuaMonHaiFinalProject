using System.ComponentModel.DataAnnotations;

namespace LTWEB_QuaMonHai_CuoiKy.Models;

public class HangHoa
{
    public int MaHh { get; set; }

    [Display(Name = "Tên hàng hóa")]
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [MaxLength(100, ErrorMessage = "Tên sản phẩm tối đa 100 ký tự")]
    public string TenHh { get; set; } = string.Empty;

    [Display(Name = "Tên alias")]
    [MaxLength(100, ErrorMessage = "Tên alias tối đa 100 ký tự")]
    public string? TenAlias { get; set; }

    [Display(Name = "Danh mục")]
    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    public int MaLoai { get; set; }

    [Display(Name = "Mô tả đơn vị")]
    [MaxLength(50, ErrorMessage = "Mô tả đơn vị tối đa 50 ký tự")]
    public string? MoTaDonVi { get; set; }

    [Display(Name = "Đơn giá")]
    [Range(0, double.MaxValue, ErrorMessage = "Đơn giá phải lớn hơn hoặc bằng 0")]
    public double? DonGia { get; set; }

    [Display(Name = "Hình ảnh")]
    public string? Hinh { get; set; }

    [Display(Name = "Ngày sản xuất")]
    [DataType(DataType.Date)]
    public DateTime NgaySx { get; set; } = DateTime.Today;

    [Display(Name = "Giảm giá")]
    [Range(0, 100, ErrorMessage = "Giảm giá nằm trong khoảng 0 - 100%")]
    public double GiamGia { get; set; }

    public int SoLanXem { get; set; }

    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Nhà cung cấp")]
    [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
    public string MaNcc { get; set; } = "NK";

    public Loai? MaLoaiNavigation { get; set; }

    public NhaCungCap? MaNccNavigation { get; set; }
}
