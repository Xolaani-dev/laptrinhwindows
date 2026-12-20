
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL;

public sealed class QuanLySinhVienDbContext(
    DbContextOptions<QuanLySinhVienDbContext> options)
    : DbContext(options)
{
    public DbSet<SinhVien> SinhViens => Set<SinhVien>();

    public static string GetConnectionString() =>
        Environment.GetEnvironmentVariable("QUANLYSINHVIEN_CONNECTION_STRING")
        ?? "Server=localhost;Database=ProjectDB;Trusted_Connection=True;TrustServerCertificate=True;";

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(GetConnectionString());
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SinhVien>(entity =>
        {
            entity.ToTable("SinhVien");

            entity.HasKey(s => s.MaSV);

            entity.Property(s => s.MaSV)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(s => s.HoTen)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(s => s.GioiTinh)
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(s => s.DiemTB)
                .HasPrecision(4, 2);
        });
    }
}
