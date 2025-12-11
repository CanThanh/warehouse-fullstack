using BuildingBlocks.Abstractions;

namespace Authorization.Entities;

/// <summary>
/// User-Role mapping
/// </summary>
public class UserRole : Entity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public string? AssignedBy { get; set; }

    // Navigation properties (same module only)
    public Role Role { get; set; } = null!;
    
    // Note: User is in Identity module, queried separately to avoid circular dependency
}
