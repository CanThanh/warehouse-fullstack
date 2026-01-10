using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Asset category entity - Danh mục tài sản (cây phân cấp)
/// </summary>
public class AssetCategory : SoftDeleteEntity
{
    /// <summary>Mã danh mục</summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>Tên danh mục</summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>Mô tả</summary>
    public string? Description { get; set; }
    
    /// <summary>ID danh mục cha</summary>
    public Guid? ParentId { get; set; }
    
    /// <summary>Thời gian sử dụng mặc định (tháng)</summary>
    public int DefaultUsefulLifeMonths { get; set; } = 60;
    
    /// <summary>Phương pháp khấu hao mặc định</summary>
    public DepreciationMethod DefaultDepreciationMethod { get; set; } = DepreciationMethod.StraightLine;
    
    /// <summary>Tỷ lệ khấu hao năm (%)</summary>
    public decimal DepreciationRate { get; set; }
    
    /// <summary>Thứ tự hiển thị</summary>
    public int DisplayOrder { get; set; }
    
    /// <summary>Kích hoạt</summary>
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public AssetCategory? Parent { get; set; }
    public ICollection<AssetCategory> Children { get; set; } = new List<AssetCategory>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
