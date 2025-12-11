using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.Roles.GetRoles;

public record GetRolesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? SortBy = null,
    string? SortDirection = "asc"
) : IRequest<Result<GetRolesResponse>>;

public record RoleDto(Guid Id, string Name, string? Description);

public record GetRolesResponse(
    List<RoleDto> Roles,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, Result<GetRolesResponse>>
{
    private readonly AuthorizationDbContext _context;

    public GetRolesQueryHandler(AuthorizationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetRolesResponse>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Roles.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(r =>
                r.Name.ToLower().Contains(searchTerm) ||
                (r.Description != null && r.Description.ToLower().Contains(searchTerm)));
        }

        // Sort
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDirection == "desc" ? query.OrderByDescending(r => r.Name) : query.OrderBy(r => r.Name),
            "description" => request.SortDirection == "desc" ? query.OrderByDescending(r => r.Description) : query.OrderBy(r => r.Description),
            _ => query.OrderBy(r => r.Name)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var roles = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => new RoleDto(r.Id, r.Name, r.Description))
            .ToListAsync(cancellationToken);

        var response = new GetRolesResponse(
            roles,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        );

        return Result.Success<GetRolesResponse>(response);
    }
}

// CreateRole
public record CreateRoleCommand(string Name, string? Description) : IRequest<Result<RoleDto>>;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<RoleDto>>
{
    private readonly AuthorizationDbContext _context;

    public CreateRoleCommandHandler(AuthorizationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<RoleDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Roles.AnyAsync(r => r.Name == request.Name, cancellationToken);
        if (exists) return Result.Failure<RoleDto>("Role name already exists");

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<RoleDto>(new RoleDto(role.Id, role.Name, role.Description));
    }
}

// UpdateRole
public record UpdateRoleCommand(Guid Id, string Name, string? Description) : IRequest<Result<RoleDto>>;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result<RoleDto>>
{
    private readonly AuthorizationDbContext _context;

    public UpdateRoleCommandHandler(AuthorizationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<RoleDto>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _context.Roles.FindAsync(new object[] { request.Id }, cancellationToken);
        if (role == null) return Result.Failure<RoleDto>("Role not found");

        var nameExists = await _context.Roles.AnyAsync(r => r.Name == request.Name && r.Id != request.Id, cancellationToken);
        if (nameExists) return Result.Failure<RoleDto>("Role name already exists");

        role.Name = request.Name;
        role.Description = request.Description;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<RoleDto>(new RoleDto(role.Id, role.Name, role.Description));
    }
}

// DeleteRole
public record DeleteRoleCommand(Guid Id) : IRequest<Result<string>>;

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public DeleteRoleCommandHandler(AuthorizationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<string>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _context.Roles.FindAsync(new object[] { request.Id }, cancellationToken);
        if (role == null) return Result.Failure<string>("Role not found");

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("Role deleted successfully");
    }
}
