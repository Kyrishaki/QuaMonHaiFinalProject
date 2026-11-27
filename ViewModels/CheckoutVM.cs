using System.ComponentModel.DataAnnotations;

namespace LTWEB_QuaMonHai_CuoiKy.ViewModels
{
    public class CheckoutVM
    {
        [Display(Name = "Họ tên người nhận")]
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [MaxLength(50, ErrorMessage = "Họ tên tối đa 50 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ giao hàng")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        [MaxLength(150, ErrorMessage = "Địa chỉ tối đa 150 ký tự")]
        public string DiaChi { get; set; } = string.Empty;

        [Display(Name = "Ghi chú thêm")]
        [MaxLength(255, ErrorMessage = "Ghi chú tối đa 255 ký tự")]
        public string? GhiChu { get; set; }
    }
}
