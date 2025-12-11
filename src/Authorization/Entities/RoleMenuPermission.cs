using BuildingBlocks.Abstractions;

namespace Authorization.Entities;

/// <summary>
/// Role-Menu-Permission mapping with granular permissions
/// </summary>
public class RoleMenuPermission : Entity
{
    public Guid RoleId { get; set; }
    public Guid MenuId { get; set; }
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool CanExport { get; set; }
    public bool CanImport { get; set; }

    // Navigation properties
    public Role Role { get; set; } = null!;
    public Menu Menu { get; set; } = null!;
}
