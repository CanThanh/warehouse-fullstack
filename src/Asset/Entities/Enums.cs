namespace Asset.Entities;

/// <summary>
/// Asset status enum
/// </summary>
public enum AssetStatus
{
    /// <summary>Đang sử dụng</summary>
    Active = 1,
    /// <summary>Đang sửa chữa</summary>
    UnderRepair = 2,
    /// <summary>Đã thanh lý</summary>
    Disposed = 3,
    /// <summary>Mất/Hư hỏng</summary>
    Lost = 4,
    /// <summary>Chờ thanh lý</summary>
    PendingDisposal = 5,
    /// <summary>Lưu kho</summary>
    InStorage = 6
}

/// <summary>
/// Depreciation method enum - Phương pháp khấu hao
/// </summary>
public enum DepreciationMethod
{
    /// <summary>Khấu hao đường thẳng</summary>
    StraightLine = 1,
    /// <summary>Khấu hao số dư giảm dần</summary>
    DecliningBalance = 2,
    /// <summary>Khấu hao theo sản lượng</summary>
    UnitsOfProduction = 3
}

/// <summary>
/// Asset transaction type enum
/// </summary>
public enum AssetTransactionType
{
    /// <summary>Tiếp nhận tài sản</summary>
    Receive = 1,
    /// <summary>Điều chuyển</summary>
    Transfer = 2,
    /// <summary>Sửa chữa</summary>
    Repair = 3,
    /// <summary>Thanh lý</summary>
    Dispose = 4,
    /// <summary>Nâng cấp</summary>
    Upgrade = 5,
    /// <summary>Kiểm kê</summary>
    Inventory = 6,
    /// <summary>Bảo dưỡng</summary>
    Maintenance = 7
}

/// <summary>
/// Inventory check result
/// </summary>
public enum InventoryResult
{
    /// <summary>Khớp</summary>
    Match = 1,
    /// <summary>Thừa</summary>
    Surplus = 2,
    /// <summary>Thiếu</summary>
    Shortage = 3,
    /// <summary>Hư hỏng</summary>
    Damaged = 4
}
