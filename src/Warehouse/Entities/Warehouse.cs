using BuildingBlocks.Abstractions;

namespace Warehouse.Entities;

/// <summary>
/// Warehouse entity - represents a physical warehouse location
/// </summary>
public class Warehouse : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
}
