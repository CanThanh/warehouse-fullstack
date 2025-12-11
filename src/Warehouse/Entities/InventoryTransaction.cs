using BuildingBlocks.Abstractions;

namespace Warehouse.Entities;

/// <summary>
/// Transaction type enum
/// </summary>
public enum TransactionType
{
    StockIn = 1,
    StockOut = 2,
    Transfer = 3,
    Adjustment = 4
}

/// <summary>
/// Inventory transaction entity - records all stock movements
/// </summary>
public class InventoryTransaction : AuditableEntity
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public Guid? DestinationWarehouseId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Quantity { get; set; }
    public decimal QuantityBefore { get; set; }
    public decimal QuantityAfter { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public Product Product { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public Warehouse? DestinationWarehouse { get; set; }
}
