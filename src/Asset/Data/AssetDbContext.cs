using BuildingBlocks.Persistence;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace Asset.Data;

/// <summary>
/// Asset database context
/// </summary>
public class AssetDbContext : BaseDbContext
{
    public AssetDbContext(DbContextOptions<AssetDbContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options, httpContextAccessor)
    {
    }

    public DbSet<Entities.Asset> Assets => Set<Entities.Asset>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<AssetTransaction> AssetTransactions => Set<AssetTransaction>();
    public DbSet<AssetDepreciation> AssetDepreciations => Set<AssetDepreciation>();
    public DbSet<AssetWarrantyClaim> AssetWarrantyClaims => Set<AssetWarrantyClaim>();
    public DbSet<AssetInventoryCheck> AssetInventoryChecks => Set<AssetInventoryCheck>();
    public DbSet<AssetInventoryItem> AssetInventoryItems => Set<AssetInventoryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // AssetCategory configuration
        modelBuilder.Entity<AssetCategory>(entity =>
        {
            entity.ToTable("AssetCategories");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasIndex(e => e.Code)
                .IsUnique();
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);
            
            entity.Property(e => e.DepreciationRate)
                .HasColumnType("decimal(5,2)");

            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Department configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasIndex(e => e.Code)
                .IsUnique();
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Description)
                .HasMaxLength(500);
            
            entity.Property(e => e.Address)
                .HasMaxLength(500);
            
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20);
            
            entity.Property(e => e.Email)
                .HasMaxLength(100);
            
            entity.Property(e => e.ManagerName)
                .HasMaxLength(100);

            entity.HasOne(e => e.Parent)
                .WithMany(e => e.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Asset configuration
        modelBuilder.Entity<Entities.Asset>(entity =>
        {
            entity.ToTable("Assets");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasIndex(e => e.Code)
                .IsUnique();
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Description)
                .HasMaxLength(1000);
            
            entity.Property(e => e.OriginalValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.CurrentValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.AccumulatedDepreciation)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.DepreciationRate)
                .HasColumnType("decimal(5,2)");
            
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100);
            
            entity.Property(e => e.Model)
                .HasMaxLength(100);
            
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(200);
            
            entity.Property(e => e.Supplier)
                .HasMaxLength(200);
            
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(50);
            
            entity.Property(e => e.Location)
                .HasMaxLength(500);
            
            entity.Property(e => e.Unit)
                .HasMaxLength(50);
            
            entity.Property(e => e.FundingSource)
                .HasMaxLength(200);
            
            entity.Property(e => e.Barcode)
                .HasMaxLength(100);
            
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(500);
            
            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.HasOne(e => e.Category)
                .WithMany(e => e.Assets)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Department)
                .WithMany(e => e.Assets)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AssetTransaction configuration
        modelBuilder.Entity<AssetTransaction>(entity =>
        {
            entity.ToTable("AssetTransactions");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Type)
                .IsRequired();
            
            entity.Property(e => e.ReferenceNumber)
                .HasMaxLength(50);
            
            entity.Property(e => e.PerformedBy)
                .HasMaxLength(100);
            
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(100);
            
            entity.Property(e => e.Cost)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.ValueBefore)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.ValueAfter)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.Notes)
                .HasMaxLength(1000);
            
            entity.Property(e => e.AttachmentUrl)
                .HasMaxLength(500);

            entity.HasOne(e => e.Asset)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.FromDepartment)
                .WithMany()
                .HasForeignKey(e => e.FromDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ToDepartment)
                .WithMany()
                .HasForeignKey(e => e.ToDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AssetDepreciation configuration
        modelBuilder.Entity<AssetDepreciation>(entity =>
        {
            entity.ToTable("AssetDepreciations");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.AssetId, e.Year, e.Month })
                .IsUnique();
            
            entity.Property(e => e.OpeningValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.DepreciationAmount)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.AccumulatedDepreciation)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.ClosingValue)
                .HasColumnType("decimal(18,2)");
            
            entity.Property(e => e.Rate)
                .HasColumnType("decimal(5,2)");
            
            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.HasOne(e => e.Asset)
                .WithMany(e => e.Depreciations)
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // AssetInventoryCheck configuration
        modelBuilder.Entity<AssetInventoryCheck>(entity =>
        {
            entity.ToTable("AssetInventoryChecks");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.HasIndex(e => e.Code)
                .IsUnique();
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20);
            
            entity.Property(e => e.PerformedBy)
                .HasMaxLength(100);
            
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(100);
            
            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.HasOne(e => e.Department)
                .WithMany()
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AssetInventoryItem configuration
        modelBuilder.Entity<AssetInventoryItem>(entity =>
        {
            entity.ToTable("AssetInventoryItems");
            entity.HasKey(e => e.Id);
            
            entity.HasIndex(e => new { e.InventoryCheckId, e.AssetId })
                .IsUnique();
            
            entity.Property(e => e.Condition)
                .HasMaxLength(200);
            
            entity.Property(e => e.ActualLocation)
                .HasMaxLength(500);
            
            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.HasOne(e => e.InventoryCheck)
                .WithMany(e => e.Items)
                .HasForeignKey(e => e.InventoryCheckId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Asset)
                .WithMany()
                .HasForeignKey(e => e.AssetId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
