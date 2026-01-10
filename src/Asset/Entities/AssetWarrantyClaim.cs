using BuildingBlocks.Abstractions;

namespace Asset.Entities;

/// <summary>
/// Warranty claim status
/// </summary>
public enum WarrantyClaimStatus
{
    Pending = 1,
    Approved = 2,
    InProgress = 3,
    Completed = 4,
    Rejected = 5
}

/// <summary>
/// Asset warranty claim entity
/// </summary>
public class AssetWarrantyClaim : AuditableEntity
{
    /// <summary>Asset ID</summary>
    public Guid AssetId { get; set; }
    
    /// <summary>Claim number</summary>
    public string ClaimNumber { get; set; } = string.Empty;
    
    /// <summary>Claim date</summary>
    public DateTime ClaimDate { get; set; }
    
    /// <summary>Issue description</summary>
    public string IssueDescription { get; set; } = string.Empty;
    
    /// <summary>Claim status</summary>
    public WarrantyClaimStatus Status { get; set; } = WarrantyClaimStatus.Pending;
    
    /// <summary>Resolution description</summary>
    public string? Resolution { get; set; }
    
    /// <summary>Resolved date</summary>
    public DateTime? ResolvedDate { get; set; }
    
    /// <summary>Service provider name</summary>
    public string? ServiceProvider { get; set; }
    
    /// <summary>Contact person</summary>
    public string? ContactPerson { get; set; }
    
    /// <summary>Contact phone</summary>
    public string? ContactPhone { get; set; }
    
    /// <summary>Repair/service cost</summary>
    public decimal Cost { get; set; }
    
    /// <summary>Notes</summary>
    public string? Notes { get; set; }

    // Navigation properties
    public Asset Asset { get; set; } = null!;
}
