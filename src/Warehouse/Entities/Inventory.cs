using BuildingBlocks.Abstractions;

namespace Warehouse.Entities;

/// <summary>
/// Inventory entity - tracks stock levels per product and warehouse
/// </summary>
public class Inventory : AuditableEntity
{
    public Guid WarehouseId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal MinQuantity { get; set; }
    public decimal MaxQuantity { get; set; }

    // Navigation properties
    public Warehouse Warehouse { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
