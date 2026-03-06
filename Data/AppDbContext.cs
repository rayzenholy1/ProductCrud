using Microsoft.EntityFrameworkCore;
using ProductCrud.Models;

namespace ProductCrud.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук Dell XPS 15", Description = "Потужний ноутбук для розробників", Price = 45999.99m, Stock = 10, Category = "Електроніка", CreatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 2, Name = "Механічна клавіатура Keychron K2", Description = "Бездротова механічна клавіатура", Price = 3499.00m, Stock = 25, Category = "Периферія", CreatedAt = new DateTime(2024, 1, 2) },
            new Product { Id = 3, Name = "Монітор LG UltraWide 34\"", Description = "Ультраширокий монітор 3440x1440", Price = 18750.00m, Stock = 7, Category = "Електроніка", CreatedAt = new DateTime(2024, 1, 3) },
            new Product { Id = 4, Name = "Мишка Logitech MX Master 3", Description = "Ергономічна бездротова мишка", Price = 2899.00m, Stock = 40, Category = "Периферія", CreatedAt = new DateTime(2024, 1, 4) },
            new Product { Id = 5, Name = "SSD Samsung 970 EVO 1TB", Description = "NVMe SSD накопичувач", Price = 3200.00m, Stock = 15, Category = "Комплектуючі", CreatedAt = new DateTime(2024, 1, 5) }
        );
    }
}
