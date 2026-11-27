namespace LTWEB_QuaMonHai_CuoiKy.Models;

public class KhachHang
{
    public string MaKh { get; set; } = string.Empty;

    public string HoTen { get; set; } = string.Empty;

    public bool GioiTinh { get; set; }

    public DateTime NgaySinh { get; set; }

    public string? DiaChi { get; set; }

    public string? DienThoai { get; set; }

    public string Email { get; set; } = string.Empty;

    public string? Hinh { get; set; }

    public bool HieuLuc { get; set; }

    public int VaiTro { get; set; }
}
