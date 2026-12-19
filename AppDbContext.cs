using CuoiBuoi5;
using Microsoft.EntityFrameworkCore;

namespace CuoiBuoi5
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-BL163KL;" +
                "Database=QuanLySinhVienEF;" +
                "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}