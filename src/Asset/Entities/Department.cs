using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Department entity - Đơn vị/Phòng ban quản lý tài sản (cây phân cấp)
/// </summary>
public class Department : SoftDeleteEntity
{
    /// <summary>Mã đơn vị</summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>Tên đơn vị</summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>Mô tả</summary>
    public string? Description { get; set; }
    
    /// <summary>ID đơn vị cha</summary>
    public Guid? ParentId { get; set; }
    
    /// <summary>Địa chỉ</summary>
    public string? Address { get; set; }
    
    /// <summary>Số điện thoại</summary>
    public string? PhoneNumber { get; set; }
    
    /// <summary>Email</summary>
    public string? Email { get; set; }
    
    /// <summary>Người phụ trách</summary>
    public string? ManagerName { get; set; }
    
    /// <summary>Thứ tự hiển thị</summary>
    public int DisplayOrder { get; set; }
    
    /// <summary>Kích hoạt</summary>
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Department? Parent { get; set; }
    public ICollection<Department> Children { get; set; } = new List<Department>();
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
