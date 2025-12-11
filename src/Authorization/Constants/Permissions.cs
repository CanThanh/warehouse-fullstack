namespace Authorization.Constants;

/// <summary>
/// Permission constants for granular access control
/// </summary>
public static class Permissions
{
    // User permissions
    public const string UsersView = "users.view";
    public const string UsersCreate = "users.create";
    public const string UsersEdit = "users.edit";
    public const string UsersDelete = "users.delete";
    public const string UsersExport = "users.export";
    public const string UsersImport = "users.import";

    // Role permissions
    public const string RolesView = "roles.view";
    public const string RolesCreate = "roles.create";
    public const string RolesEdit = "roles.edit";
    public const string RolesDelete = "roles.delete";
    public const string RolesAssignPermissions = "roles.assign_permissions";

    // Group permissions
    public const string GroupsView = "groups.view";
    public const string GroupsCreate = "groups.create";
    public const string GroupsEdit = "groups.edit";
    public const string GroupsDelete = "groups.delete";
    public const string GroupsAssignRoles = "groups.assign_roles";

    // Menu permissions
    public const string MenusView = "menus.view";
    public const string MenusCreate = "menus.create";
    public const string MenusEdit = "menus.edit";
    public const string MenusDelete = "menus.delete";

    // Get all permissions
    public static List<string> GetAllPermissions()
    {
        return typeof(Permissions)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(f => f.FieldType == typeof(string))
            .Select(f => f.GetValue(null)?.ToString() ?? string.Empty)
            .Where(v => !string.IsNullOrEmpty(v))
            .ToList();
    }
}

/// <summary>
/// System roles
/// </summary>
public static class SystemRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Admin = "Admin";
    public const string User = "User";
}
