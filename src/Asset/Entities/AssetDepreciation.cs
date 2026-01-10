using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Asset depreciation entity - Bản ghi khấu hao
/// </summary>
public class AssetDepreciation : AuditableEntity
{
    /// <summary>ID tài sản</summary>
    public Guid AssetId { get; set; }
    
    /// <summary>Kỳ khấu hao (năm)</summary>
    public int Year { get; set; }
    
    /// <summary>Kỳ khấu hao (tháng)</summary>
    public int Month { get; set; }
    
    /// <summary>Giá trị đầu kỳ</summary>
    public decimal OpeningValue { get; set; }
    
    /// <summary>Giá trị khấu hao trong kỳ</summary>
    public decimal DepreciationAmount { get; set; }
    
    /// <summary>Lũy kế khấu hao</summary>
    public decimal AccumulatedDepreciation { get; set; }
    
    /// <summary>Giá trị còn lại cuối kỳ</summary>
    public decimal ClosingValue { get; set; }
    
    /// <summary>Phương pháp khấu hao</summary>
    public DepreciationMethod Method { get; set; }
    
    /// <summary>Tỷ lệ khấu hao áp dụng (%)</summary>
    public decimal Rate { get; set; }
    
    /// <summary>Ghi chú</summary>
    public string? Notes { get; set; }
    
    /// <summary>Đã khóa sổ</summary>
    public bool IsLocked { get; set; }

    // Navigation properties
    public Asset Asset { get; set; } = null!;
}
