using ForHer.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data;

// DbContext trung tâm: kết nối EF Core với SQL Server.
// Dùng bộ entity chính thức của dự án (namespace ForHer.Web.Models).
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Các bảng dữ liệu
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Color> Colors => Set<Color>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Danh mục: mã danh mục không được trùng
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Code).HasMaxLength(50).IsRequired();
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.Slug).HasMaxLength(120);
            e.Property(c => c.ImageUrl).HasMaxLength(255);

            e.HasIndex(c => c.Code).IsUnique();
        });

        // Sản phẩm: mã SKU không được trùng
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            e.Property(p => p.Name).HasMaxLength(200).IsRequired();
            e.Property(p => p.Slug).HasMaxLength(250);
            e.Property(p => p.Material).HasMaxLength(100);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.Property(p => p.OldPrice).HasPrecision(18, 2);

            e.HasIndex(p => p.Sku).IsUnique();
            e.HasIndex(p => p.Slug);

            e.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Biến thể: mã SKU biến thể không được trùng
        modelBuilder.Entity<ProductVariant>(e =>
        {
            e.Property(v => v.VariantSku).HasMaxLength(80).IsRequired();
            e.Property(v => v.Size).HasMaxLength(20).IsRequired();
            e.Property(v => v.ColorName).HasMaxLength(50).IsRequired();
            e.Property(v => v.ColorHex).HasMaxLength(20);
            e.Property(v => v.PriceAdjustment).HasPrecision(18, 2);

            e.HasIndex(v => v.VariantSku).IsUnique();

            e.HasOne(v => v.Product)
                .WithMany(p => p.Variants)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Hình ảnh sản phẩm
        modelBuilder.Entity<ProductImage>(e =>
        {
            e.Property(i => i.ImageUrl).HasMaxLength(255).IsRequired();

            e.HasOne(i => i.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Bảng màu
        modelBuilder.Entity<Color>(e =>
        {
            e.Property(c => c.Code).HasMaxLength(30).IsRequired();
            e.Property(c => c.Name).HasMaxLength(50).IsRequired();
            e.Property(c => c.HexCode).HasMaxLength(20).IsRequired();

            e.HasIndex(c => c.Code).IsUnique();
        });

        // Kích cỡ
        modelBuilder.Entity<Size>(e =>
        {
            e.Property(s => s.Code).HasMaxLength(20).IsRequired();
            e.Property(s => s.Name).HasMaxLength(50).IsRequired();

            e.HasIndex(s => s.Code).IsUnique();
        });
    }
}
