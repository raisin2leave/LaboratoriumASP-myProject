using Microsoft.EntityFrameworkCore;
using ProductData.Entities;

namespace Data;

public class AppDbContext : DbContext 
{ 
    public DbSet<ProductEntity> Products { get; set; } 
    
    private string DbPath { get; set; } 
    
    public AppDbContext() 
    { 
        var folder = Environment.SpecialFolder.LocalApplicationData; 
        var path = Environment.GetFolderPath(folder); 
        DbPath = System.IO.Path.Join(path, "products.db"); 
    }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        var folder = Environment.SpecialFolder.LocalApplicationData; 
        var path = Environment.GetFolderPath(folder); 
        DbPath = System.IO.Path.Join(path, "products.db"); 
    }


    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>().HasData(
            new ProductEntity() 
            { 
                Id = 1, 
                Name = "Wireless Mouse", 
                Price = 150.99m, 
                Producer = "InputGear", 
                ProductionDate = new DateTime(2024, 08, 20),
                Priority = 3, // High (3) from your enum
                Description = "Ergonomic gaming mouse.",
                Created = new DateTime(2024, 08, 20)
            },
            new ProductEntity() 
            { 
                Id = 2, 
                Name = "USB-C Hub", 
                Price = 99.00m, 
                Producer = "ConnectPro", 
                ProductionDate = new DateTime(2025, 01, 10),
                Priority = 1, // Low (1) from your enum
                Description = "7-in-1 multi-port hub.",
                Created = new DateTime(2025, 01, 10)
            }
        );
    }
}