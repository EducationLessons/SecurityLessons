using Microsoft.EntityFrameworkCore;

namespace InjectionAndSsrf.Api;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsSecret { get; set; }
}

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    // Two public products and one that no customer may see.
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<Product>().HasData(
        new Product { Id = 1, Name = "Keyboard" },
        new Product { Id = 2, Name = "Mouse" },
        new Product { Id = 3, Name = "New console (secret until May)", IsSecret = true });
}
