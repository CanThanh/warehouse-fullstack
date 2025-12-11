using BuildingBlocks.Abstractions;

namespace Authorization.Entities;

/// <summary>
/// Menu entity with tree structure
/// </summary>
public class Menu : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? Icon { get; set; }
    public string? Route { get; set; }
    public int Order { get; set; }
    public Guid? ParentId { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Menu? Parent { get; set; }
    public ICollection<Menu> Children { get; set; } = new List<Menu>();
    public ICollection<RoleMenuPermission> RoleMenuPermissions { get; set; } = new List<RoleMenuPermission>();
}
