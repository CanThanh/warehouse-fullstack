using BuildingBlocks.Abstractions;

namespace Authorization.Entities;

/// <summary>
/// Group-Role mapping
/// </summary>
public class GroupRole : Entity
{
    public Guid GroupId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public string? AssignedBy { get; set; }

    // Navigation properties
    public Group Group { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
