using Microsoft.EntityFrameworkCore;

namespace lab11_A.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=LAPTOP-CV3RB2JL\\SQLEXPRESS02;Database=Lab11DB;Trusted_Connection=True;TrustServerCertificate=True"
                );
            }
        }
    }
}