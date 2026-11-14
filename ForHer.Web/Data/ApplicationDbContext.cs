using ForHer.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data;

// DbContext trung tâm: kết nối EF Core với SQL Server
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Các bảng dữ liệu
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductColor> ProductColors => Set<ProductColor>();
    public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Cấu hình bảng Category
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.ImageUrl).HasMaxLength(300);
        });

        // Cấu hình bảng Product
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(200).IsRequired();
            e.Property(p => p.Material).HasMaxLength(100);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.Property(p => p.OldPrice).HasPrecision(18, 2);

            e.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Cấu hình bảng ProductColor
        modelBuilder.Entity<ProductColor>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(50).IsRequired();
            e.Property(c => c.Hex).HasMaxLength(20);

            e.HasOne(c => c.Product)
                .WithMany(p => p.Colors)
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Cấu hình bảng ProductSize
        modelBuilder.Entity<ProductSize>(e =>
        {
            e.Property(s => s.Name).HasMaxLength(20).IsRequired();

            e.HasOne(s => s.Product)
                .WithMany(p => p.Sizes)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Cấu hình bảng ProductImage
        modelBuilder.Entity<ProductImage>(e =>
        {
            e.Property(i => i.Url).HasMaxLength(300).IsRequired();

            e.HasOne(i => i.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
