using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Asset entity - Tài sản công
/// </summary>
public class Asset : SoftDeleteEntity
{
    /// <summary>Mã tài sản</summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>Tên tài sản</summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>Mô tả</summary>
    public string? Description { get; set; }
    
    /// <summary>ID danh mục tài sản</summary>
    public Guid CategoryId { get; set; }
    
    /// <summary>ID đơn vị quản lý</summary>
    public Guid DepartmentId { get; set; }
    
    /// <summary>Nguyên giá (giá mua)</summary>
    public decimal OriginalValue { get; set; }
    
    /// <summary>Giá trị còn lại</summary>
    public decimal CurrentValue { get; set; }
    
    /// <summary>Giá trị đã khấu hao</summary>
    public decimal AccumulatedDepreciation { get; set; }
    
    /// <summary>Ngày mua/tiếp nhận</summary>
    public DateTime AcquisitionDate { get; set; }
    
    /// <summary>Ngày bắt đầu sử dụng</summary>
    public DateTime? UsageStartDate { get; set; }
    
    /// <summary>Ngày hết khấu hao</summary>
    public DateTime? DepreciationEndDate { get; set; }
    
    /// <summary>Số serial</summary>
    public string? SerialNumber { get; set; }
    
    /// <summary>Model/Kiểu</summary>
    public string? Model { get; set; }
    
    /// <summary>Nhà sản xuất</summary>
    public string? Manufacturer { get; set; }
    
    /// <summary>Nhà cung cấp</summary>
    public string? Supplier { get; set; }
    
    /// <summary>Số hóa đơn</summary>
    public string? InvoiceNumber { get; set; }
    
    /// <summary>Ngày hóa đơn</summary>
    public DateTime? InvoiceDate { get; set; }
    
    /// <summary>Vị trí đặt tài sản</summary>
    public string? Location { get; set; }
    
    /// <summary>Trạng thái tài sản</summary>
    public AssetStatus Status { get; set; } = AssetStatus.Active;
    
    /// <summary>Thời gian sử dụng (tháng)</summary>
    public int UsefulLifeMonths { get; set; }
    
    /// <summary>Phương pháp khấu hao</summary>
    public DepreciationMethod DepreciationMethod { get; set; } = DepreciationMethod.StraightLine;
    
    /// <summary>Tỷ lệ khấu hao năm (%)</summary>
    public decimal DepreciationRate { get; set; }
    
    /// <summary>Số lượng</summary>
    public int Quantity { get; set; } = 1;
    
    /// <summary>Đơn vị tính</summary>
    public string? Unit { get; set; }
    
    /// <summary>Nguồn hình thành (ngân sách, viện trợ, tự có...)</summary>
    public string? FundingSource { get; set; }
    
    /// <summary>Thời hạn bảo hành (tháng)</summary>
    public int WarrantyMonths { get; set; }
    
    /// <summary>Ngày hết bảo hành</summary>
    public DateTime? WarrantyEndDate { get; set; }
    
    /// <summary>Mã QR/Barcode</summary>
    public string? Barcode { get; set; }
    
    /// <summary>Đường dẫn ảnh</summary>
    public string? ImageUrl { get; set; }
    
    /// <summary>Ghi chú</summary>
    public string? Notes { get; set; }

    // Navigation properties
    public AssetCategory Category { get; set; } = null!;
    public Department Department { get; set; } = null!;
    public ICollection<AssetTransaction> Transactions { get; set; } = new List<AssetTransaction>();
    public ICollection<AssetDepreciation> Depreciations { get; set; } = new List<AssetDepreciation>();
}
