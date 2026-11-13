using Microsoft.EntityFrameworkCore;

namespace forher.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Khai báo các DbSet cho entity của dự án tại đây.
        // Ví dụ: public DbSet<Product> Products { get; set; }
    }
}
