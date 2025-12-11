using BuildingBlocks.Persistence;
using Warehouse.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace Warehouse.Data;

/// <summary>
/// Warehouse database context
/// </summary>
public class WarehouseDbContext : BaseDbContext
{
    public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options, httpContextAccessor)
    {
    }

    public DbSet<Entities.Warehouse> Warehouses => Set<Entities.Warehouse>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Warehouse configuration
        modelBuilder.Entity<Entities.Warehouse>(entity =>
        {
            entity.ToTable("Warehouses");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.HasIndex(e => e.Name)
                .IsUnique();
            
            entity.Property(e => e.Location)
                .HasMaxLength(500);
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);
        });

        // ProductCategory configuration
        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("ProductCategories");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            entity.HasIndex(e => e.Name)
                .IsUnique();
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.SKU)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasIndex(e => e.SKU)
                .IsUnique();
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Description)
                .HasMaxLength(1000);
            
            entity.Property(e => e.Unit)
                .HasMaxLength(20);
            
            entity.Property(e => e.Barcode)
                .HasMaxLength(50);
            
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Category)
                .WithMany(e => e.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Inventory configuration
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("Inventories");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.WarehouseId, e.ProductId })
                .IsUnique();
            
            entity.Property(e => e.Quantity)
                .HasColumnType("decimal(18,4)");
            
            entity.Property(e => e.MinQuantity)
                .HasColumnType("decimal(18,4)");
            
            entity.Property(e => e.MaxQuantity)
                .HasColumnType("decimal(18,4)");

            entity.HasOne(e => e.Warehouse)
                .WithMany(e => e.Inventories)
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Product)
                .WithMany(e => e.Inventories)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // InventoryTransaction configuration
        modelBuilder.Entity<InventoryTransaction>(entity =>
        {
            entity.ToTable("InventoryTransactions");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Type)
                .IsRequired();
            
            entity.Property(e => e.Quantity)
                .HasColumnType("decimal(18,4)");
            
            entity.Property(e => e.QuantityBefore)
                .HasColumnType("decimal(18,4)");
            
            entity.Property(e => e.QuantityAfter)
                .HasColumnType("decimal(18,4)");
            
            entity.Property(e => e.ReferenceNumber)
                .HasMaxLength(50);
            
            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.HasOne(e => e.Product)
                .WithMany(e => e.InventoryTransactions)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Warehouse)
                .WithMany(e => e.InventoryTransactions)
                .HasForeignKey(e => e.WarehouseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.DestinationWarehouse)
                .WithMany()
                .HasForeignKey(e => e.DestinationWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
