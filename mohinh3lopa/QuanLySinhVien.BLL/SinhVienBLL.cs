using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL;

public sealed class SinhVienBLL(SinhVienDAL sinhVienDAL)
{
    public Task InitializeDatabaseAsync(CancellationToken cancellationToken = default) =>
        sinhVienDAL.InitializeDatabaseAsync(cancellationToken);

    public Task<List<SinhVien>> LayDanhSachAsync(string? tuKhoa = null, CancellationToken cancellationToken = default) =>
        sinhVienDAL.LayDanhSachAsync(tuKhoa, cancellationToken);

    public async Task ThemAsync(SinhVien sinhVien, CancellationToken cancellationToken = default)
    {
        Validate(sinhVien);
        await sinhVienDAL.ThemAsync(Normalize(sinhVien), cancellationToken);
    }

    public async Task CapNhatAsync(SinhVien sinhVien, CancellationToken cancellationToken = default)
    {
        Validate(sinhVien);
        await sinhVienDAL.CapNhatAsync(Normalize(sinhVien), cancellationToken);
    }

    public Task XoaAsync(string maSV, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(maSV))
        {
            throw new ArgumentException("Vui lòng chọn sinh viên cần xóa.", nameof(maSV));
        }

        return sinhVienDAL.XoaAsync(maSV.Trim(), cancellationToken);
    }

    private static void Validate(SinhVien sinhVien)
    {
        ArgumentNullException.ThrowIfNull(sinhVien);

        if (string.IsNullOrWhiteSpace(sinhVien.MaSV))
        {
            throw new ArgumentException("Mã sinh viên không được để trống.");
        }

        if (sinhVien.MaSV.Trim().Length > 20)
        {
            throw new ArgumentException("Mã sinh viên không được vượt quá 20 ký tự.");
        }

        if (string.IsNullOrWhiteSpace(sinhVien.HoTen))
        {
            throw new ArgumentException("Họ tên không được để trống.");
        }

        if (sinhVien.HoTen.Trim().Length > 100)
        {
            throw new ArgumentException("Họ tên không được vượt quá 100 ký tự.");
        }

        if (sinhVien.NgaySinh.Date > DateTime.Today)
        {
            throw new ArgumentException("Ngày sinh không được ở tương lai.");
        }

        if (sinhVien.GioiTinh is not ("Nam" or "Nữ"))
        {
            throw new ArgumentException("Vui lòng chọn giới tính hợp lệ.");
        }

        if (sinhVien.DiemTB is < 0 or > 10)
        {
            throw new ArgumentException("Điểm trung bình phải nằm trong khoảng 0 đến 10.");
        }
    }

    private static SinhVien Normalize(SinhVien sinhVien) => new()
    {
        MaSV = sinhVien.MaSV.Trim(),
        HoTen = sinhVien.HoTen.Trim(),
        NgaySinh = sinhVien.NgaySinh.Date,
        GioiTinh = sinhVien.GioiTinh.Trim(),
        DiemTB = sinhVien.DiemTB
    };
}
