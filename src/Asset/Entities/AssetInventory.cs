using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Asset inventory entity - Đợt kiểm kê tài sản
/// </summary>
public class AssetInventoryCheck : AuditableEntity
{
    /// <summary>Mã đợt kiểm kê</summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>Tên đợt kiểm kê</summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>ID đơn vị kiểm kê</summary>
    public Guid DepartmentId { get; set; }
    
    /// <summary>Ngày bắt đầu</summary>
    public DateTime StartDate { get; set; }
    
    /// <summary>Ngày kết thúc</summary>
    public DateTime? EndDate { get; set; }
    
    /// <summary>Trạng thái (Draft, InProgress, Completed)</summary>
    public string Status { get; set; } = "Draft";
    
    /// <summary>Người thực hiện</summary>
    public string? PerformedBy { get; set; }
    
    /// <summary>Người phê duyệt</summary>
    public string? ApprovedBy { get; set; }
    
    /// <summary>Ngày phê duyệt</summary>
    public DateTime? ApprovedDate { get; set; }
    
    /// <summary>Ghi chú</summary>
    public string? Notes { get; set; }

    // Navigation properties
    public Department Department { get; set; } = null!;
    public ICollection<AssetInventoryItem> Items { get; set; } = new List<AssetInventoryItem>();
}

/// <summary>
/// Asset inventory item - Chi tiết kiểm kê từng tài sản
/// </summary>
public class AssetInventoryItem : AuditableEntity
{
    /// <summary>ID đợt kiểm kê</summary>
    public Guid InventoryCheckId { get; set; }
    
    /// <summary>ID tài sản</summary>
    public Guid AssetId { get; set; }
    
    /// <summary>Số lượng sổ sách</summary>
    public int BookQuantity { get; set; }
    
    /// <summary>Số lượng thực tế</summary>
    public int ActualQuantity { get; set; }
    
    /// <summary>Chênh lệch</summary>
    public int Difference { get; set; }
    
    /// <summary>Kết quả</summary>
    public InventoryResult Result { get; set; }
    
    /// <summary>Tình trạng tài sản</summary>
    public string? Condition { get; set; }
    
    /// <summary>Vị trí thực tế</summary>
    public string? ActualLocation { get; set; }
    
    /// <summary>Ghi chú</summary>
    public string? Notes { get; set; }

    // Navigation properties
    public AssetInventoryCheck InventoryCheck { get; set; } = null!;
    public Asset Asset { get; set; } = null!;
}
