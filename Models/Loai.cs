namespace LTWEB_QuaMonHai_CuoiKy.Models;

public class Loai
{
    public int MaLoai { get; set; }

    public string TenLoai { get; set; } = string.Empty;

    public string? TenLoaiAlias { get; set; }

    public string? MoTa { get; set; }

    public string? Hinh { get; set; }
}
