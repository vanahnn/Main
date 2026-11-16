using ForHer.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data;

// DbContext trung tâm: kết nối EF Core với SQL Server.
// Kế thừa IdentityDbContext để có sẵn bảng Users/Roles (ASP.NET Core Identity).
// Dùng bộ entity chính thức của dự án (namespace ForHer.Web.Models).
public class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, string>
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
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartDetail> CartDetails => Set<CartDetail>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Policy> Policies => Set<Policy>();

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

        // Khách hàng: số điện thoại dùng để tra cứu khách quen
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.FullName).HasMaxLength(150).IsRequired();
            e.Property(c => c.Phone).HasMaxLength(20).IsRequired();
            e.Property(c => c.Email).HasMaxLength(100);

            e.HasIndex(c => c.Phone);
        });

        // Địa chỉ nhận hàng: thuộc về một khách hàng
        modelBuilder.Entity<Address>(e =>
        {
            e.Property(a => a.ReceiverName).HasMaxLength(150).IsRequired();
            e.Property(a => a.Phone).HasMaxLength(20).IsRequired();
            e.Property(a => a.StreetAddress).HasMaxLength(300).IsRequired();
            e.Property(a => a.District).HasMaxLength(100);
            e.Property(a => a.City).HasMaxLength(100);

            e.HasOne(a => a.Customer)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Giỏ hàng: gắn theo phiên (SessionKey), có thể gắn thêm khách hàng
        modelBuilder.Entity<Cart>(e =>
        {
            e.Property(c => c.SessionKey).HasMaxLength(100).IsRequired();
            e.HasIndex(c => c.SessionKey);

            e.HasOne(c => c.Customer)
                .WithMany(cu => cu.Carts)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Chi tiết giỏ hàng: một giỏ có nhiều dòng sản phẩm
        modelBuilder.Entity<CartDetail>(e =>
        {
            e.Property(d => d.Size).HasMaxLength(20).IsRequired();
            e.Property(d => d.ColorName).HasMaxLength(50).IsRequired();
            e.Property(d => d.UnitPrice).HasPrecision(18, 2);

            e.HasOne(d => d.Cart)
                .WithMany(c => c.CartDetails)
                .HasForeignKey(d => d.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Đơn hàng: có thể gắn với khách hàng (khách vãng lai thì để trống)
        modelBuilder.Entity<Order>(e =>
        {
            e.HasOne(o => o.Customer).WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.SetNull);
        });

        // Lịch sử xử lý đơn hàng: thuộc về một đơn hàng
        modelBuilder.Entity<OrderStatusHistory>(e =>
        {
            e.Property(h => h.Status).HasMaxLength(50).IsRequired();
            e.Property(h => h.Note).HasMaxLength(500);

            e.HasOne(h => h.Order).WithMany(o => o.StatusHistories)
                .HasForeignKey(h => h.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        // Banner trang chủ
        modelBuilder.Entity<Banner>(e =>
        {
            e.Property(b => b.Title).HasMaxLength(200).IsRequired();
            e.Property(b => b.ImageUrl).HasMaxLength(255);
            e.Property(b => b.LinkUrl).HasMaxLength(300);
            e.Property(b => b.Description).HasMaxLength(300);
        });

        // Chính sách cửa hàng: Slug không trùng, nội dung lưu dạng text dài
        modelBuilder.Entity<Policy>(e =>
        {
            e.Property(p => p.Title).HasMaxLength(200).IsRequired();
            e.Property(p => p.Slug).HasMaxLength(250).IsRequired();
            e.Property(p => p.PolicyType).HasMaxLength(50);

            e.HasIndex(p => p.Slug).IsUnique();
        });
    }
}
