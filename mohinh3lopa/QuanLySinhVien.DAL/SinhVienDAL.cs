using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public sealed class SinhVienDAL
{
    public async Task InitializeDatabaseAsync(CancellationToken cancellationToken = default)
    {
        await using var db = CreateContext();
        await db.Database.MigrateAsync(cancellationToken);
    }

    public async Task<List<SinhVien>> LayDanhSachAsync(string? tuKhoa = null, CancellationToken cancellationToken = default)
    {
        await using var db = CreateContext();
        var query = db.SinhViens.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var keyword = tuKhoa.Trim();
            query = query.Where(sinhVien => sinhVien.MaSV.Contains(keyword) || sinhVien.HoTen.Contains(keyword));
        }

        return await query
            .OrderBy(sinhVien => sinhVien.MaSV)
            .ToListAsync(cancellationToken);
    }

    public async Task ThemAsync(SinhVien sinhVien, CancellationToken cancellationToken = default)
    {
        await using var db = CreateContext();
        db.SinhViens.Add(sinhVien);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task CapNhatAsync(SinhVien sinhVien, CancellationToken cancellationToken = default)
    {
        await using var db = CreateContext();
        var sinhVienHienTai = await db.SinhViens.FindAsync([sinhVien.MaSV], cancellationToken);
        if (sinhVienHienTai is null)
        {
            throw new InvalidOperationException($"Không tìm thấy sinh viên có mã '{sinhVien.MaSV}'.");
        }

        sinhVienHienTai.HoTen = sinhVien.HoTen;
        sinhVienHienTai.NgaySinh = sinhVien.NgaySinh;
        sinhVienHienTai.GioiTinh = sinhVien.GioiTinh;
        sinhVienHienTai.DiemTB = sinhVien.DiemTB;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task XoaAsync(string maSV, CancellationToken cancellationToken = default)
    {
        await using var db = CreateContext();
        var sinhVien = await db.SinhViens.FindAsync([maSV], cancellationToken);
        if (sinhVien is null)
        {
            throw new InvalidOperationException($"Không tìm thấy sinh viên có mã '{maSV}'.");
        }

        db.SinhViens.Remove(sinhVien);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static QuanLySinhVienDbContext CreateContext()
    {
        return new QuanLySinhVienDbContext(new DbContextOptions<QuanLySinhVienDbContext>());
    }
}
