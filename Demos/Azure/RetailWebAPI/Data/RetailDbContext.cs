using Microsoft.EntityFrameworkCore;
using RetailWebAPI.Models;

namespace RetailWebAPI.Data;

public class RetailDbContext : DbContext
{
    public RetailDbContext(
        DbContextOptions<RetailDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.ProductName)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Product_Price", "[Price] > 0");

                t.HasCheckConstraint(
                    "CK_Product_Stock", "[StockQuantity] >= 0");
            });

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Category = "Electronics",
                Price = 55000,
                StockQuantity = 20,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Wireless Mouse",
                Category = "Electronics",
                Price = 850,
                StockQuantity = 100,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                ProductId = 3,
                ProductName = "Office Chair",
                Category = "Furniture",
                Price = 6500,
                StockQuantity = 30,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                ProductId = 4,
                ProductName = "Study Table",
                Category = "Furniture",
                Price = 8500,
                StockQuantity = 15,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                ProductId = 5,
                ProductName = "Notebook",
                Category = "Stationery",
                Price = 120,
                StockQuantity = 200,
                IsActive = true,
                CreatedAt = new DateTime(
                    2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}