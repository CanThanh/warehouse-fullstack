using BuildingBlocks.Abstractions;

namespace Authorization.Entities;

/// <summary>
/// Group entity
/// </summary>
public class Group : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation properties
    public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
    public ICollection<GroupRole> GroupRoles { get; set; } = new List<GroupRole>();
}
