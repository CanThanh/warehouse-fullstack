using BuildingBlocks.Common;
using BuildingBlocks.Security;
using Authorization.Data;
using Identity.Data;
using Identity.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.Users;

// DTOs
public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    bool IsActive,
    bool EmailConfirmed,
    DateTime? LastLoginAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<string> Roles
);

public record UserDetailDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    bool IsActive,
    bool EmailConfirmed,
    DateTime? LastLoginAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<RoleInfoDto> Roles,
    List<GroupInfoDto> Groups
);

public record RoleInfoDto(Guid Id, string Name);
public record GroupInfoDto(Guid Id, string Name);

public record GetUsersResponse(
    List<UserDto> Users,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// GetUsers
public record GetUsersQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? SortBy = null,
    string? SortDirection = "asc"
) : IRequest<Result<GetUsersResponse>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<GetUsersResponse>>
{
    private readonly IdentityDbContext _identityContext;
    private readonly AuthorizationDbContext _authContext;

    public GetUsersQueryHandler(IdentityDbContext identityContext, AuthorizationDbContext authContext)
    {
        _identityContext = identityContext;
        _authContext = authContext;
    }

    public async Task<Result<GetUsersResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _identityContext.Users.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(searchTerm) ||
                u.FirstName.ToLower().Contains(searchTerm) ||
                u.LastName.ToLower().Contains(searchTerm));
        }

        // Sort
        query = request.SortBy?.ToLower() switch
        {
            "email" => request.SortDirection == "desc" ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
            "firstname" => request.SortDirection == "desc" ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            "lastname" => request.SortDirection == "desc" ? query.OrderByDescending(u => u.LastName) : query.OrderBy(u => u.LastName),
            "createdat" => request.SortDirection == "desc" ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ => query.OrderBy(u => u.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var usersList = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        // Load roles for users
        var userIds = usersList.Select(u => u.Id).ToList();
        var userRoles = await _authContext.UserRoles
            .Where(ur => userIds.Contains(ur.UserId))
            .Include(ur => ur.Role)
            .ToListAsync(cancellationToken);

        var users = usersList.Select(u => new UserDto(
            u.Id,
            u.Email,
            u.FirstName,
            u.LastName,
            u.PhoneNumber,
            u.IsActive,
            u.EmailConfirmed,
            u.LastLoginAt,
            u.CreatedAt,
            u.UpdatedAt,
            userRoles.Where(ur => ur.UserId == u.Id).Select(ur => ur.Role.Name).ToList()
        )).ToList();

        return Result.Success(new GetUsersResponse(users, totalCount, request.PageNumber, request.PageSize, totalPages));
    }
}

// GetUserById
public record GetUserByIdQuery(Guid Id) : IRequest<Result<UserDetailDto>>;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailDto>>
{
    private readonly IdentityDbContext _identityContext;
    private readonly AuthorizationDbContext _authContext;

    public GetUserByIdQueryHandler(IdentityDbContext identityContext, AuthorizationDbContext authContext)
    {
        _identityContext = identityContext;
        _authContext = authContext;
    }

    public async Task<Result<UserDetailDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _identityContext.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null) return Result.Failure<UserDetailDto>("User not found");

        // Load roles
        var roles = await _authContext.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Include(ur => ur.Role)
            .Select(ur => new RoleInfoDto(ur.Role.Id, ur.Role.Name))
            .ToListAsync(cancellationToken);

        // Load groups
        var groups = await _authContext.UserGroups
            .Where(ug => ug.UserId == user.Id)
            .Include(ug => ug.Group)
            .Select(ug => new GroupInfoDto(ug.Group.Id, ug.Group.Name))
            .ToListAsync(cancellationToken);

        return Result.Success(new UserDetailDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.IsActive,
            user.EmailConfirmed,
            user.LastLoginAt,
            user.CreatedAt,
            user.UpdatedAt,
            roles,
            groups
        ));
    }
}

// CreateUser
public record CreateUserCommand(string Email, string Password, string FirstName, string LastName, string? PhoneNumber = null) : IRequest<Result<UserDto>>;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
    }
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IdentityDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IdentityDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);
        if (existingUser != null) return Result.Failure<UserDto>("Email already exists");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName, user.PhoneNumber,
            user.IsActive, user.EmailConfirmed, user.LastLoginAt, user.CreatedAt, user.UpdatedAt,
            new List<string>()
        ));
    }
}

// UpdateUser
public record UpdateUserCommand(Guid Id, string Email, string FirstName, string LastName, string? PhoneNumber, bool IsActive) : IRequest<Result<UserDto>>;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
    }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IdentityDbContext _identityContext;
    private readonly AuthorizationDbContext _authContext;

    public UpdateUserCommandHandler(IdentityDbContext identityContext, AuthorizationDbContext authContext)
    {
        _identityContext = identityContext;
        _authContext = authContext;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityContext.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null) return Result.Failure<UserDto>("User not found");

        var emailExists = await _identityContext.Users.AnyAsync(u => u.Email == request.Email && u.Id != request.Id, cancellationToken);
        if (emailExists) return Result.Failure<UserDto>("Email already exists");

        user.Email = request.Email;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _identityContext.SaveChangesAsync(cancellationToken);

        // Load roles
        var roles = await _authContext.UserRoles
            .Where(ur => ur.UserId == user.Id)
            .Include(ur => ur.Role)
            .Select(ur => ur.Role.Name)
            .ToListAsync(cancellationToken);

        return Result.Success(new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName, user.PhoneNumber,
            user.IsActive, user.EmailConfirmed, user.LastLoginAt, user.CreatedAt, user.UpdatedAt,
            roles
        ));
    }
}

// DeleteUser
public record DeleteUserCommand(Guid Id) : IRequest<Result<string>>;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result<string>>
{
    private readonly IdentityDbContext _context;

    public DeleteUserCommandHandler(IdentityDbContext context) => _context = context;

    public async Task<Result<string>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user == null) return Result.Failure<string>("User not found");

        // Soft delete
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success("User deleted successfully");
    }
}
