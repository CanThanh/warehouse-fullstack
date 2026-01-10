using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Asset transaction entity - Lịch sử biến động tài sản
/// </summary>
public class AssetTransaction : AuditableEntity
{
    /// <summary>ID tài sản</summary>
    public Guid AssetId { get; set; }
    
    /// <summary>Loại giao dịch</summary>
    public AssetTransactionType Type { get; set; }
    
    /// <summary>Ngày giao dịch</summary>
    public DateTime TransactionDate { get; set; }
    
    /// <summary>Mã phiếu/chứng từ</summary>
    public string? ReferenceNumber { get; set; }
    
    /// <summary>ID đơn vị nguồn (điều chuyển từ)</summary>
    public Guid? FromDepartmentId { get; set; }
    
    /// <summary>ID đơn vị đích (điều chuyển đến)</summary>
    public Guid? ToDepartmentId { get; set; }
    
    /// <summary>Người thực hiện</summary>
    public string? PerformedBy { get; set; }
    
    /// <summary>Người phê duyệt</summary>
    public string? ApprovedBy { get; set; }
    
    /// <summary>Ngày phê duyệt</summary>
    public DateTime? ApprovedDate { get; set; }
    
    /// <summary>Chi phí (sửa chữa, nâng cấp...)</summary>
    public decimal? Cost { get; set; }
    
    /// <summary>Giá trị trước giao dịch</summary>
    public decimal? ValueBefore { get; set; }
    
    /// <summary>Giá trị sau giao dịch</summary>
    public decimal? ValueAfter { get; set; }
    
    /// <summary>Ghi chú</summary>
    public string? Notes { get; set; }
    
    /// <summary>Đường dẫn file đính kèm</summary>
    public string? AttachmentUrl { get; set; }

    // Navigation properties
    public Asset Asset { get; set; } = null!;
    public Department? FromDepartment { get; set; }
    public Department? ToDepartment { get; set; }
}
