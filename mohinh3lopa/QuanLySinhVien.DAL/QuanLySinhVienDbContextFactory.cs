using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuanLySinhVien.DAL;

public sealed class QuanLySinhVienDbContextFactory
    : IDesignTimeDbContextFactory<QuanLySinhVienDbContext>
{
    public QuanLySinhVienDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<QuanLySinhVienDbContext>();
        optionsBuilder.UseSqlServer(QuanLySinhVienDbContext.GetConnectionString());
        return new QuanLySinhVienDbContext(optionsBuilder.Options);
    }
}
