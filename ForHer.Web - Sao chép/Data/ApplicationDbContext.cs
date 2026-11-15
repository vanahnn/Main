
using ForHer.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ForHer.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        // ==========================================
        // 1. KHỞI TẠO DATABASE CONTEXT
        // ==========================================
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ==========================================
        // 2. KHAI BÁO CÁC BẢNG DATABASE
        // ==========================================

        // Danh mục sản phẩm
        public DbSet<Category> Categories { get; set; }
            = null!;

        // Sản phẩm
        public DbSet<Product> Products { get; set; }
            = null!;

        // Biến thể sản phẩm: Size, Màu, Tồn kho
        public DbSet<ProductVariant> ProductVariants { get; set; }
            = null!;

        // Người dùng
        public DbSet<User> Users { get; set; }
            = null!;

        // Cửa hàng / Chi nhánh
        public DbSet<Store> Stores { get; set; }
            = null!;

        // Đơn hàng
        public DbSet<Order> Orders { get; set; }
            = null!;

        // Chi tiết đơn hàng
        public DbSet<OrderDetail> OrderDetails { get; set; }
            = null!;

        // ==========================================
        // 3. CẤU HÌNH ENTITY FRAMEWORK CORE
        // ==========================================
        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ======================================
            // 4. CẤU HÌNH BẢNG PRODUCT VARIANTS
            // ======================================

            // Mỗi sản phẩm không được trùng
            // tổ hợp ProductId + Size + Color
            modelBuilder.Entity<ProductVariant>()
                .HasIndex(v => new
                {
                    v.ProductId,
                    v.Size,
                    v.Color
                })
                .IsUnique();

            // Một sản phẩm có nhiều biến thể
            modelBuilder.Entity<ProductVariant>()
                .HasOne(v => v.Product)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Size bắt buộc, tối đa 20 ký tự
            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.Size)
                .IsRequired()
                .HasMaxLength(20);

            // Màu bắt buộc, tối đa 50 ký tự
            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.Color)
                .IsRequired()
                .HasMaxLength(50);

            // Tồn kho mặc định bằng 0
            modelBuilder.Entity<ProductVariant>()
                .Property(v => v.StockQuantity)
                .HasDefaultValue(0);

            // Không cho phép tồn kho âm
            modelBuilder.Entity<ProductVariant>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_ProductVariants_StockQuantity",
                    "[StockQuantity] >= 0"
                ));
        }
    }
}
