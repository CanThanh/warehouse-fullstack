using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.RoleMenuPermissions;

// DTOs
public record RoleMenuPermissionDto(
    Guid RoleId,
    Guid MenuId,
    string MenuName,
    bool CanView,
    bool CanCreate,
    bool CanEdit,
    bool CanDelete,
    bool CanExport,
    bool CanImport);

public record MenuRolePermissionDto(
    Guid MenuId,
    Guid RoleId,
    string RoleName,
    bool CanView,
    bool CanCreate,
    bool CanEdit,
    bool CanDelete,
    bool CanExport,
    bool CanImport);

// SetRoleMenuPermissions
public record SetRoleMenuPermissionsCommand(
    Guid RoleId,
    Guid MenuId,
    bool CanView,
    bool CanCreate,
    bool CanEdit,
    bool CanDelete,
    bool CanExport,
    bool CanImport) : IRequest<Result<RoleMenuPermissionDto>>;

public class SetRoleMenuPermissionsCommandValidator : AbstractValidator<SetRoleMenuPermissionsCommand>
{
    public SetRoleMenuPermissionsCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.MenuId).NotEmpty();
    }
}

public class SetRoleMenuPermissionsCommandHandler : IRequestHandler<SetRoleMenuPermissionsCommand, Result<RoleMenuPermissionDto>>
{
    private readonly AuthorizationDbContext _context;

    public SetRoleMenuPermissionsCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<RoleMenuPermissionDto>> Handle(SetRoleMenuPermissionsCommand request, CancellationToken cancellationToken)
    {
        // Check if role exists
        var roleExists = await _context.Roles.AnyAsync(r => r.Id == request.RoleId, cancellationToken);
        if (!roleExists) return Result.Failure<RoleMenuPermissionDto>("Role not found");

        // Check if menu exists
        var menu = await _context.Menus.FindAsync(new object[] { request.MenuId }, cancellationToken);
        if (menu == null) return Result.Failure<RoleMenuPermissionDto>("Menu not found");

        // Check if permission already exists
        var permission = await _context.RoleMenuPermissions
            .FirstOrDefaultAsync(rmp => rmp.RoleId == request.RoleId && rmp.MenuId == request.MenuId, cancellationToken);

        if (permission == null)
        {
            // Create new permission
            permission = new RoleMenuPermission
            {
                Id = Guid.NewGuid(),
                RoleId = request.RoleId,
                MenuId = request.MenuId,
                CanView = request.CanView,
                CanCreate = request.CanCreate,
                CanEdit = request.CanEdit,
                CanDelete = request.CanDelete,
                CanExport = request.CanExport,
                CanImport = request.CanImport
            };
            _context.RoleMenuPermissions.Add(permission);
        }
        else
        {
            // Update existing permission
            permission.CanView = request.CanView;
            permission.CanCreate = request.CanCreate;
            permission.CanEdit = request.CanEdit;
            permission.CanDelete = request.CanDelete;
            permission.CanExport = request.CanExport;
            permission.CanImport = request.CanImport;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<RoleMenuPermissionDto>(new RoleMenuPermissionDto(
            permission.RoleId,
            permission.MenuId,
            menu.Name,
            permission.CanView,
            permission.CanCreate,
            permission.CanEdit,
            permission.CanDelete,
            permission.CanExport,
            permission.CanImport));
    }
}

// GetRoleMenuPermissions
public record GetRoleMenuPermissionsQuery(Guid RoleId) : IRequest<Result<List<RoleMenuPermissionDto>>>;

public class GetRoleMenuPermissionsQueryValidator : AbstractValidator<GetRoleMenuPermissionsQuery>
{
    public GetRoleMenuPermissionsQueryValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class GetRoleMenuPermissionsQueryHandler : IRequestHandler<GetRoleMenuPermissionsQuery, Result<List<RoleMenuPermissionDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetRoleMenuPermissionsQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<RoleMenuPermissionDto>>> Handle(GetRoleMenuPermissionsQuery request, CancellationToken cancellationToken)
    {
        var permissions = await _context.RoleMenuPermissions
            .Where(rmp => rmp.RoleId == request.RoleId)
            .Join(_context.Menus,
                rmp => rmp.MenuId,
                m => m.Id,
                (rmp, m) => new RoleMenuPermissionDto(
                    rmp.RoleId,
                    rmp.MenuId,
                    m.Name,
                    rmp.CanView,
                    rmp.CanCreate,
                    rmp.CanEdit,
                    rmp.CanDelete,
                    rmp.CanExport,
                    rmp.CanImport))
            .ToListAsync(cancellationToken);

        return Result<List<RoleMenuPermissionDto>>.Success(permissions);
    }
}

// GetMenuRolePermissions
public record GetMenuRolePermissionsQuery(Guid MenuId) : IRequest<Result<List<MenuRolePermissionDto>>>;

public class GetMenuRolePermissionsQueryValidator : AbstractValidator<GetMenuRolePermissionsQuery>
{
    public GetMenuRolePermissionsQueryValidator()
    {
        RuleFor(x => x.MenuId).NotEmpty();
    }
}

public class GetMenuRolePermissionsQueryHandler : IRequestHandler<GetMenuRolePermissionsQuery, Result<List<MenuRolePermissionDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetMenuRolePermissionsQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<MenuRolePermissionDto>>> Handle(GetMenuRolePermissionsQuery request, CancellationToken cancellationToken)
    {
        var permissions = await _context.RoleMenuPermissions
            .Where(rmp => rmp.MenuId == request.MenuId)
            .Join(_context.Roles,
                rmp => rmp.RoleId,
                r => r.Id,
                (rmp, r) => new MenuRolePermissionDto(
                    rmp.MenuId,
                    rmp.RoleId,
                    r.Name,
                    rmp.CanView,
                    rmp.CanCreate,
                    rmp.CanEdit,
                    rmp.CanDelete,
                    rmp.CanExport,
                    rmp.CanImport))
            .ToListAsync(cancellationToken);

        return Result<List<MenuRolePermissionDto>>.Success(permissions);
    }
}

// DeleteRoleMenuPermission
public record DeleteRoleMenuPermissionCommand(Guid RoleId, Guid MenuId) : IRequest<Result<string>>;

public class DeleteRoleMenuPermissionCommandValidator : AbstractValidator<DeleteRoleMenuPermissionCommand>
{
    public DeleteRoleMenuPermissionCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.MenuId).NotEmpty();
    }
}

public class DeleteRoleMenuPermissionCommandHandler : IRequestHandler<DeleteRoleMenuPermissionCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public DeleteRoleMenuPermissionCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<string>> Handle(DeleteRoleMenuPermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _context.RoleMenuPermissions
            .FirstOrDefaultAsync(rmp => rmp.RoleId == request.RoleId && rmp.MenuId == request.MenuId, cancellationToken);

        if (permission == null) return Result.Failure<string>("Permission not found");

        _context.RoleMenuPermissions.Remove(permission);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("Permission deleted successfully");
    }
}
