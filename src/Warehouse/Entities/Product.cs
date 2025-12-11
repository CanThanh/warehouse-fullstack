using BuildingBlocks.Abstractions;

namespace Warehouse.Entities;

/// <summary>
/// Product entity
/// </summary>
public class Product : SoftDeleteEntity
{
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Unit { get; set; }
    public string? Barcode { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ProductCategory Category { get; set; } = null!;
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
}
