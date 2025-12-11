using BuildingBlocks.Common;
using Authorization.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.Permissions;

// DTOs
public record UserPermissionDto(
    string MenuName,
    string? MenuRoute,
    string? MenuIcon,
    Guid? ParentId,
    int Order,
    bool CanView,
    bool CanCreate,
    bool CanEdit,
    bool CanDelete,
    bool CanExport,
    bool CanImport);

// GetUserPermissions - Aggregates permissions from direct roles + group roles
public record GetUserPermissionsQuery(Guid UserId) : IRequest<Result<List<UserPermissionDto>>>;

public class GetUserPermissionsQueryValidator : AbstractValidator<GetUserPermissionsQuery>
{
    public GetUserPermissionsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class GetUserPermissionsQueryHandler : IRequestHandler<GetUserPermissionsQuery, Result<List<UserPermissionDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetUserPermissionsQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<UserPermissionDto>>> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken)
    {
        // Get all role IDs for the user (direct roles + group roles)
        var directRoleIds = await _context.UserRoles
            .Where(ur => ur.UserId == request.UserId)
            .Select(ur => ur.RoleId)
            .ToListAsync(cancellationToken);

        var groupRoleIds = await _context.UserGroups
            .Where(ug => ug.UserId == request.UserId)
            .Join(_context.GroupRoles,
                ug => ug.GroupId,
                gr => gr.GroupId,
                (ug, gr) => gr.RoleId)
            .ToListAsync(cancellationToken);

        var allRoleIds = directRoleIds.Union(groupRoleIds).Distinct().ToList();

        if (!allRoleIds.Any())
        {
            return Result<List<UserPermissionDto>>.Success(new List<UserPermissionDto>());
        }

        // Get all permissions for these roles and aggregate them
        var permissions = await _context.RoleMenuPermissions
            .Where(rmp => allRoleIds.Contains(rmp.RoleId))
            .Join(_context.Menus,
                rmp => rmp.MenuId,
                m => m.Id,
                (rmp, m) => new
                {
                    m.Name,
                    m.Route,
                    m.Icon,
                    m.ParentId,
                    m.Order,
                    m.IsActive,
                    rmp.CanView,
                    rmp.CanCreate,
                    rmp.CanEdit,
                    rmp.CanDelete,
                    rmp.CanExport,
                    rmp.CanImport
                })
            .Where(x => x.IsActive)
            .ToListAsync(cancellationToken);

        // Aggregate permissions by menu (OR logic - if any role grants permission, user has it)
        var aggregatedPermissions = permissions
            .GroupBy(p => new { p.Name, p.Route, p.Icon, p.ParentId, p.Order })
            .Select(g => new UserPermissionDto(
                g.Key.Name,
                g.Key.Route,
                g.Key.Icon,
                g.Key.ParentId,
                g.Key.Order,
                g.Any(p => p.CanView),
                g.Any(p => p.CanCreate),
                g.Any(p => p.CanEdit),
                g.Any(p => p.CanDelete),
                g.Any(p => p.CanExport),
                g.Any(p => p.CanImport)))
            .OrderBy(p => p.Order)
            .ToList();

        return Result<List<UserPermissionDto>>.Success(aggregatedPermissions);
    }
}
