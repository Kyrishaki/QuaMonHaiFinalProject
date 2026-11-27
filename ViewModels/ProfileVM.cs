using LTWEB_QuaMonHai_CuoiKy.Helpers;
using System.ComponentModel.DataAnnotations;

namespace LTWEB_QuaMonHai_CuoiKy.ViewModels
{
    /// <summary>
    /// DTO/ViewModel cho Hồ sơ cá nhân - không chứa các trường nhạy cảm như MatKhau, RandomKey (Chương 3 - DTO & Chương 5 - Security).
    /// </summary>
    public class ProfileVM
    {
        public string MaKh { get; set; } = string.Empty;

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [MaxLength(50, ErrorMessage = "Tối đa 50 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [Display(Name = "Giới tính")]
        public bool GioiTinh { get; set; } = true;

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        [AgeRange]
        public DateTime NgaySinh { get; set; } = DateTime.Today.AddYears(-18);

        [Display(Name = "Địa chỉ liên hệ")]
        [MaxLength(60, ErrorMessage = "Tối đa 60 ký tự")]
        public string? DiaChi { get; set; }

        [Display(Name = "Số điện thoại")]
        [MaxLength(10, ErrorMessage = "Số điện thoại tối đa 10 ký tự")]
        [RegularExpression(@"^(0(3|5|7|8|9)\d{8})?$", ErrorMessage = "Số điện thoại phải đủ 10 số và đúng định dạng VN")]
        public string? DienThoai { get; set; }

        [Display(Name = "Địa chỉ Email")]
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; } = string.Empty;

        public string? Hinh { get; set; }

        public int VaiTro { get; set; }
    }
}
