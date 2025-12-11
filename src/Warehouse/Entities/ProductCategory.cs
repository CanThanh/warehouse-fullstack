using BuildingBlocks.Abstractions;

namespace Warehouse.Entities;

/// <summary>
/// Product category entity (matches DB table ProductCategories)
/// </summary>
public class ProductCategory : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ProductCategory? Parent { get; set; }
    public ICollection<ProductCategory> Children { get; set; } = new List<ProductCategory>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
