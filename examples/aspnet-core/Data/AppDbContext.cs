// Code mẫu minh họa cấu trúc đồ án để tham khảo cách tổ chức thư mục, không phải source đầy đủ của sản phẩm. Bản đầy đủ kèm báo cáo Word, slide và hướng dẫn cài đặt xem tại https://hotrolaptrinh.github.io/

using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Models;

namespace QuanLyDoAn.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<SanPham> SanPhams => Set<SanPham>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasIndex(e => e.Ten);
            entity.Property(e => e.Gia).HasPrecision(15, 2);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);
        });
    }
}
