using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.UserGroups;

// DTOs
public record UserGroupDto(Guid UserId, Guid GroupId, string GroupName, DateTime AssignedAt, string? AssignedBy);
public record GroupUserDto(Guid UserId, Guid GroupId, string UserEmail, string UserName, DateTime AssignedAt);

// AddUserToGroup
public record AddUserToGroupCommand(Guid UserId, Guid GroupId, string? AssignedBy = null) : IRequest<Result<UserGroupDto>>;

public class AddUserToGroupCommandValidator : AbstractValidator<AddUserToGroupCommand>
{
    public AddUserToGroupCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.GroupId).NotEmpty();
    }
}

public class AddUserToGroupCommandHandler : IRequestHandler<AddUserToGroupCommand, Result<UserGroupDto>>
{
    private readonly AuthorizationDbContext _context;

    public AddUserToGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<UserGroupDto>> Handle(AddUserToGroupCommand request, CancellationToken cancellationToken)
    {
        // Check if group exists
        var group = await _context.Groups.FindAsync(new object[] { request.GroupId }, cancellationToken);
        if (group == null) return Result.Failure<UserGroupDto>("Group not found");

        // Check if already assigned
        var exists = await _context.UserGroups.AnyAsync(
            ug => ug.UserId == request.UserId && ug.GroupId == request.GroupId,
            cancellationToken);
        if (exists) return Result.Failure<UserGroupDto>("User is already in this group");

        var userGroup = new UserGroup
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            GroupId = request.GroupId,
            AssignedAt = DateTime.UtcNow,
            AssignedBy = request.AssignedBy
        };

        _context.UserGroups.Add(userGroup);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<UserGroupDto>(new UserGroupDto(
            userGroup.UserId,
            userGroup.GroupId,
            group.Name,
            userGroup.AssignedAt,
            userGroup.AssignedBy));
    }
}

// RemoveUserFromGroup
public record RemoveUserFromGroupCommand(Guid UserId, Guid GroupId) : IRequest<Result<string>>;

public class RemoveUserFromGroupCommandValidator : AbstractValidator<RemoveUserFromGroupCommand>
{
    public RemoveUserFromGroupCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.GroupId).NotEmpty();
    }
}

public class RemoveUserFromGroupCommandHandler : IRequestHandler<RemoveUserFromGroupCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public RemoveUserFromGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<string>> Handle(RemoveUserFromGroupCommand request, CancellationToken cancellationToken)
    {
        var userGroup = await _context.UserGroups
            .FirstOrDefaultAsync(ug => ug.UserId == request.UserId && ug.GroupId == request.GroupId, cancellationToken);

        if (userGroup == null) return Result.Failure<string>("User is not in this group");

        _context.UserGroups.Remove(userGroup);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("User removed from group successfully");
    }
}

// GetUserGroups
public record GetUserGroupsQuery(Guid UserId) : IRequest<Result<List<UserGroupDto>>>;

public class GetUserGroupsQueryValidator : AbstractValidator<GetUserGroupsQuery>
{
    public GetUserGroupsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class GetUserGroupsQueryHandler : IRequestHandler<GetUserGroupsQuery, Result<List<UserGroupDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetUserGroupsQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<UserGroupDto>>> Handle(GetUserGroupsQuery request, CancellationToken cancellationToken)
    {
        var userGroups = await _context.UserGroups
            .Where(ug => ug.UserId == request.UserId)
            .Include(ug => ug.Group)
            .Select(ug => new UserGroupDto(
                ug.UserId,
                ug.GroupId,
                ug.Group.Name,
                ug.AssignedAt,
                ug.AssignedBy))
            .ToListAsync(cancellationToken);

        return Result<List<UserGroupDto>>.Success(userGroups);
    }
}

// GetGroupUsers
public record GetGroupUsersQuery(Guid GroupId) : IRequest<Result<List<GroupUserDto>>>;

public class GetGroupUsersQueryValidator : AbstractValidator<GetGroupUsersQuery>
{
    public GetGroupUsersQueryValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
    }
}

public class GetGroupUsersQueryHandler : IRequestHandler<GetGroupUsersQuery, Result<List<GroupUserDto>>>
{
    private readonly AuthorizationDbContext _context;

    public GetGroupUsersQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<List<GroupUserDto>>> Handle(GetGroupUsersQuery request, CancellationToken cancellationToken)
    {
        var groupUsers = await _context.UserGroups
            .Where(ug => ug.GroupId == request.GroupId)
            .Select(ug => new GroupUserDto(
                ug.UserId,
                ug.GroupId,
                "", // Email - will be populated by frontend
                "", // UserName - will be populated by frontend  
                ug.AssignedAt))
            .ToListAsync(cancellationToken);

        return Result<List<GroupUserDto>>.Success(groupUsers);
    }
}
