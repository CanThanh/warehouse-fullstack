using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.UserRoles;

// DTOs
public record UserRoleDto(Guid UserId, Guid RoleId, string RoleName, DateTime AssignedAt, string? AssignedBy);
public record RoleUserDto(Guid UserId, Guid RoleId, string UserEmail, string UserName, DateTime AssignedAt);

// AssignRoleToUser
public record AssignRoleToUserCommand(Guid UserId, Guid RoleId, string? AssignedBy = null) : IRequest<Result<UserRoleDto>>;

public class AssignRoleToUserCommandValidator : AbstractValidator<AssignRoleToUserCommand>
{
    public AssignRoleToUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, Result<UserRoleDto>>
{
    private readonly AuthorizationDbContext _context;

    public AssignRoleToUserCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<UserRoleDto>> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        // Check if role exists
        var role = await _context.Roles.FindAsync(new object[] { request.RoleId }, cancellationToken);
        if (role == null) return Result.Failure<UserRoleDto>("Role not found");

        // Check if already assigned
        var exists = await _context.UserRoles.AnyAsync(
            ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId,
            cancellationToken);
        if (exists) return Result.Failure<UserRoleDto>("Role is already assigned to this user");

        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            RoleId = request.RoleId,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = request.AssignedBy
        };

        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<UserRoleDto>(new UserRoleDto(
            userRole.UserId,
            userRole.RoleId,
            role.Name,
            userRole.AssignedAt,
            userRole.AssignedBy));
    }
}

// RemoveRoleFromUser
public record RemoveRoleFromUserCommand(Guid UserId, Guid RoleId) : IRequest<Result<string>>;

public class RemoveRoleFromUserCommandValidator : AbstractValidator<RemoveRoleFromUserCommand>
{
    public RemoveRoleFromUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class RemoveRoleFromUserCommandHandler : IRequestHandler<RemoveRoleFromUserCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public RemoveRoleFromUserCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<string>> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
    {
        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == request.UserId && ur.RoleId == request.RoleId, cancellationToken);

        if (userRole == null) return Result.Failure<string>("Role is not assigned to this user");

        _context.UserRoles.Remove(userRole);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("Role removed from user successfully");
    }
}

// GetUserRoles
public record GetUserRolesQuery(Guid UserId) : IRequest<Result<List<UserRoleDto>>>;

public class GetUserRolesQueryValidator : AbstractValidator<GetUserRolesQuery>
{
    public GetUserRolesQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, Result<List<UserRoleDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetUserRolesQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<UserRoleDto>>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
    {
        var userRoles = await _context.UserRoles
            .Where(ur => ur.UserId == request.UserId)
            .Join(_context.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new UserRoleDto(
                    ur.UserId,
                    ur.RoleId,
                    r.Name,
                    ur.AssignedAt,
                    ur.AssignedBy))
            .ToListAsync(cancellationToken);

        return Result<List<UserRoleDto>>.Success(userRoles);
    }
}

// GetRoleUsers
public record GetRoleUsersQuery(Guid RoleId) : IRequest<Result<List<RoleUserDto>>>;

public class GetRoleUsersQueryValidator : AbstractValidator<GetRoleUsersQuery>
{
    public GetRoleUsersQueryValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
    }
}

public class GetRoleUsersQueryHandler : IRequestHandler<GetRoleUsersQuery, Result<List<RoleUserDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetRoleUsersQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<RoleUserDto>>> Handle(GetRoleUsersQuery request, CancellationToken cancellationToken)
    {
        var roleUsers = await _context.UserRoles
            .Where(ur => ur.RoleId == request.RoleId)
            .Select(ur => new RoleUserDto(
                ur.UserId,
                ur.RoleId,
                "", // Email - will be populated by frontend
                "", // UserName - will be populated by frontend
                ur.AssignedAt))
            .ToListAsync(cancellationToken);

        return Result<List<RoleUserDto>>.Success(roleUsers);
    }
}
