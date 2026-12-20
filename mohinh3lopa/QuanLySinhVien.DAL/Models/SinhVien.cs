namespace QuanLySinhVien.DAL.Models;

public sealed class SinhVien
{
    public string MaSV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; } = string.Empty;
    public decimal DiemTB { get; set; }
}
