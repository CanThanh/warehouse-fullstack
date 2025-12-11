using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.GroupRoles;

// DTOs
public record GroupRoleDto(Guid GroupId, Guid RoleId, string RoleName, DateTime AssignedAt, string? AssignedBy);
public record RoleGroupDto(Guid GroupId, Guid RoleId, string GroupName, DateTime AssignedAt);

// AssignRoleToGroup
public record AssignRoleToGroupCommand(Guid GroupId, Guid RoleId, string? AssignedBy = null) : IRequest<Result<GroupRoleDto>>;

public class AssignRoleToGroupCommandValidator : AbstractValidator<AssignRoleToGroupCommand>
{
    public AssignRoleToGroupCommandValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class AssignRoleToGroupCommandHandler : IRequestHandler<AssignRoleToGroupCommand, Result<GroupRoleDto>>
{
    private readonly AuthorizationDbContext _context;

    public AssignRoleToGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<GroupRoleDto>> Handle(AssignRoleToGroupCommand request, CancellationToken cancellationToken)
    {
        // Check if group exists
        var groupExists = await _context.Groups.AnyAsync(g => g.Id == request.GroupId, cancellationToken);
        if (!groupExists) return Result.Failure<GroupRoleDto>("Group not found");

        // Check if role exists
        var role = await _context.Roles.FindAsync(new object[] { request.RoleId }, cancellationToken);
        if (role == null) return Result.Failure<GroupRoleDto>("Role not found");

        // Check if already assigned
        var exists = await _context.GroupRoles.AnyAsync(
            gr => gr.GroupId == request.GroupId && gr.RoleId == request.RoleId,
            cancellationToken);
        if (exists) return Result.Failure<GroupRoleDto>("Role is already assigned to this group");

        var groupRole = new GroupRole
        {
            Id = Guid.NewGuid(),
            GroupId = request.GroupId,
            RoleId = request.RoleId,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = request.AssignedBy
        };

        _context.GroupRoles.Add(groupRole);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<GroupRoleDto>(new GroupRoleDto(
            groupRole.GroupId,
            groupRole.RoleId,
            role.Name,
            groupRole.AssignedAt,
            groupRole.AssignedBy));
    }
}

// RemoveRoleFromGroup
public record RemoveRoleFromGroupCommand(Guid GroupId, Guid RoleId) : IRequest<Result<string>>;

public class RemoveRoleFromGroupCommandValidator : AbstractValidator<RemoveRoleFromGroupCommand>
{
    public RemoveRoleFromGroupCommandValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class RemoveRoleFromGroupCommandHandler : IRequestHandler<RemoveRoleFromGroupCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public RemoveRoleFromGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<string>> Handle(RemoveRoleFromGroupCommand request, CancellationToken cancellationToken)
    {
        var groupRole = await _context.GroupRoles
            .FirstOrDefaultAsync(gr => gr.GroupId == request.GroupId && gr.RoleId == request.RoleId, cancellationToken);

        if (groupRole == null) return Result.Failure<string>("Role is not assigned to this group");

        _context.GroupRoles.Remove(groupRole);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("Role removed from group successfully");
    }
}

// GetGroupRoles
public record GetGroupRolesQuery(Guid GroupId) : IRequest<Result<List<GroupRoleDto>>>;

public class GetGroupRolesQueryValidator : AbstractValidator<GetGroupRolesQuery>
{
    public GetGroupRolesQueryValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
    }
}

public class GetGroupRolesQueryHandler : IRequestHandler<GetGroupRolesQuery, Result<List<GroupRoleDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetGroupRolesQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<GroupRoleDto>>> Handle(GetGroupRolesQuery request, CancellationToken cancellationToken)
    {
        var groupRoles = await _context.GroupRoles
            .Where(gr => gr.GroupId == request.GroupId)
            .Join(_context.Roles,
                gr => gr.RoleId,
                r => r.Id,
                (gr, r) => new GroupRoleDto(
                    gr.GroupId,
                    gr.RoleId,
                    r.Name,
                    gr.AssignedAt,
                    gr.AssignedBy))
            .ToListAsync(cancellationToken);

        return Result<List<GroupRoleDto>>.Success(groupRoles);
    }
}

// GetRoleGroups
public record GetRoleGroupsQuery(Guid RoleId) : IRequest<Result<List<RoleGroupDto>>>;

public class GetRoleGroupsQueryValidator : AbstractValidator<GetRoleGroupsQuery>
{
    public GetRoleGroupsQueryValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class GetRoleGroupsQueryHandler : IRequestHandler<GetRoleGroupsQuery, Result<List<RoleGroupDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetRoleGroupsQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<RoleGroupDto>>> Handle(GetRoleGroupsQuery request, CancellationToken cancellationToken)
    {
        var roleGroups = await _context.GroupRoles
            .Where(gr => gr.RoleId == request.RoleId)
            .Join(_context.Groups,
                gr => gr.GroupId,
                g => g.Id,
                (gr, g) => new RoleGroupDto(
                    g.Id,
                    gr.RoleId,
                    g.Name,
                    gr.AssignedAt))
            .ToListAsync(cancellationToken);

        return Result<List<RoleGroupDto>>.Success(roleGroups);
    }
}
