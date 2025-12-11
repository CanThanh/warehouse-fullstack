using BuildingBlocks.Abstractions;

namespace Authorization.Entities;

/// <summary>
/// User-Group mapping
/// </summary>
public class UserGroup : Entity
{
    public Guid UserId { get; set; }
    public Guid GroupId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public string? AssignedBy { get; set; }

    // Navigation properties (same module only)
    public Group Group { get; set; } = null!;
    
    // Note: User is in Identity module, queried separately to avoid circular dependency
}
