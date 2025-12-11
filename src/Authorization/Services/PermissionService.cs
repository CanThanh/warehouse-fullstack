using Authorization.Data;
using Authorization.Entities;
using BuildingBlocks.Caching;
using Microsoft.EntityFrameworkCore;

namespace Authorization.Services;

/// <summary>
/// Permission service for checking user permissions
/// </summary>
public interface IPermissionService
{
    Task<List<string>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default);
    Task InvalidateUserCacheAsync(Guid userId);
}

public class PermissionService : IPermissionService
{
    private readonly AuthorizationDbContext _context;
    private readonly ICacheService _cacheService;

    public PermissionService(AuthorizationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<List<string>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Try to get from cache
        var cacheKey = CacheKeys.UserPermissionsKey(userId);
        var cachedPermissions = await _cacheService.GetAsync<List<string>>(cacheKey, cancellationToken);
        
        if (cachedPermissions != null)
            return cachedPermissions;

        // Get permissions from database
        var permissions = new List<string>();

        // Get permissions from direct user roles
        var userRolePermissions = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Include(ur => ur.Role)
                .ThenInclude(r => r.RoleMenuPermissions)
                    .ThenInclude(rmp => rmp.Menu)
            .SelectMany(ur => ur.Role.RoleMenuPermissions)
            .ToListAsync(cancellationToken);

        // Get permissions from user groups
        var groupRolePermissions = await _context.UserGroups
            .Where(ug => ug.UserId == userId)
            .Include(ug => ug.Group)
                .ThenInclude(g => g.GroupRoles)
                    .ThenInclude(gr => gr.Role)
                        .ThenInclude(r => r.RoleMenuPermissions)
                            .ThenInclude(rmp => rmp.Menu)
            .SelectMany(ug => ug.Group.GroupRoles)
            .SelectMany(gr => gr.Role.RoleMenuPermissions)
            .ToListAsync(cancellationToken);

        // Combine all permissions
        var allPermissions = userRolePermissions.Concat(groupRolePermissions).Distinct();

        foreach (var rmp in allPermissions)
        {
            var menuName = rmp.Menu.Name;
            if (rmp.CanView) permissions.Add($"{menuName}.view");
            if (rmp.CanCreate) permissions.Add($"{menuName}.create");
            if (rmp.CanEdit) permissions.Add($"{menuName}.edit");
            if (rmp.CanDelete) permissions.Add($"{menuName}.delete");
            if (rmp.CanExport) permissions.Add($"{menuName}.export");
            if (rmp.CanImport) permissions.Add($"{menuName}.import");
        }

        permissions = permissions.Distinct().ToList();

        // Cache permissions for 1 hour
        await _cacheService.SetAsync(cacheKey, permissions, TimeSpan.FromHours(1), cancellationToken);

        return permissions;
    }

    public async Task<List<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var roles = new List<string>();

        // Get direct roles
        var directRoles = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Include(ur => ur.Role)
            .Select(ur => ur.Role.Name)
            .ToListAsync(cancellationToken);

        // Get roles from groups
        var groupRoles = await _context.UserGroups
            .Where(ug => ug.UserId == userId)
            .Include(ug => ug.Group)
                .ThenInclude(g => g.GroupRoles)
                    .ThenInclude(gr => gr.Role)
            .SelectMany(ug => ug.Group.GroupRoles)
            .Select(gr => gr.Role.Name)
            .ToListAsync(cancellationToken);

        roles = directRoles.Concat(groupRoles).Distinct().ToList();
        return roles;
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken = default)
    {
        var permissions = await GetUserPermissionsAsync(userId, cancellationToken);
        return permissions.Contains(permission);
    }

    public async Task InvalidateUserCacheAsync(Guid userId)
    {
        var cacheKey = CacheKeys.UserPermissionsKey(userId);
        await _cacheService.RemoveAsync(cacheKey);
        
        var menuCacheKey = CacheKeys.UserMenuKey(userId);
        await _cacheService.RemoveAsync(menuCacheKey);
    }
}
