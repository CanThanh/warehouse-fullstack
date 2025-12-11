using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.Groups;

// DTOs
public record GroupDto(Guid Id, string Name, string? Description);

public record GetGroupsResponse(
    List<GroupDto> Groups,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// GetGroups
public record GetGroupsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? SortBy = null,
    string? SortDirection = "asc"
) : IRequest<Result<GetGroupsResponse>>;

public class GetGroupsQueryHandler : IRequestHandler<GetGroupsQuery, Result<GetGroupsResponse>>
{
    private readonly AuthorizationDbContext _context;

    public GetGroupsQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<GetGroupsResponse>> Handle(GetGroupsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Groups.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(g =>
                g.Name.ToLower().Contains(searchTerm) ||
                (g.Description != null && g.Description.ToLower().Contains(searchTerm)));
        }

        // Sort
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDirection == "desc" ? query.OrderByDescending(g => g.Name) : query.OrderBy(g => g.Name),
            "description" => request.SortDirection == "desc" ? query.OrderByDescending(g => g.Description) : query.OrderBy(g => g.Description),
            _ => query.OrderBy(g => g.Name)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var groups = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(g => new GroupDto(g.Id, g.Name, g.Description))
            .ToListAsync(cancellationToken);

        var response = new GetGroupsResponse(
            groups,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        );

        return Result.Success<GetGroupsResponse>(response);
    }
}

// CreateGroup
public record CreateGroupCommand(string Name, string? Description) : IRequest<Result<GroupDto>>;

public class CreateGroupCommandValidator : AbstractValidator<CreateGroupCommand>
{
    public CreateGroupCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, Result<GroupDto>>
{
    private readonly AuthorizationDbContext _context;

    public CreateGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<GroupDto>> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Groups.AnyAsync(g => g.Name == request.Name, cancellationToken);
        if (exists) return Result.Failure<GroupDto>("Group name already exists");

        var group = new Group
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description
        };

        _context.Groups.Add(group);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<GroupDto>(new GroupDto(group.Id, group.Name, group.Description));
    }
}

// UpdateGroup
public record UpdateGroupCommand(Guid Id, string Name, string? Description) : IRequest<Result<GroupDto>>;

public class UpdateGroupCommandValidator : AbstractValidator<UpdateGroupCommand>
{
    public UpdateGroupCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class UpdateGroupCommandHandler : IRequestHandler<UpdateGroupCommand, Result<GroupDto>>
{
    private readonly AuthorizationDbContext _context;

    public UpdateGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<GroupDto>> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _context.Groups.FindAsync(new object[] { request.Id }, cancellationToken);
        if (group == null) return Result.Failure<GroupDto>("Group not found");

        var nameExists = await _context.Groups.AnyAsync(g => g.Name == request.Name && g.Id != request.Id, cancellationToken);
        if (nameExists) return Result.Failure<GroupDto>("Group name already exists");

        group.Name = request.Name;
        group.Description = request.Description;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<GroupDto>(new GroupDto(group.Id, group.Name, group.Description));
    }
}

// DeleteGroup
public record DeleteGroupCommand(Guid Id) : IRequest<Result<string>>;

public class DeleteGroupCommandHandler : IRequestHandler<DeleteGroupCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public DeleteGroupCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<string>> Handle(DeleteGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _context.Groups.FindAsync(new object[] { request.Id }, cancellationToken);
        if (group == null) return Result.Failure<string>("Group not found");

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("Group deleted successfully");
    }
}
