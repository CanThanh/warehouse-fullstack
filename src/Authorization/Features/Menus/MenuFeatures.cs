using BuildingBlocks.Common;
using Authorization.Data;
using Authorization.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Authorization.Features.Menus;

// DTOs
public record MenuDto(Guid Id, string Name, string? Route, string? Icon, Guid? ParentId, int Order, bool IsActive);

public record GetMenusResponse(
    List<MenuDto> Menus,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// GetMenus
public record GetMenusQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? SortBy = null,
    string? SortDirection = "asc"
) : IRequest<Result<GetMenusResponse>>;

public class GetMenusQueryHandler : IRequestHandler<GetMenusQuery, Result<GetMenusResponse>>
{
    private readonly AuthorizationDbContext _context;

    public GetMenusQueryHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<GetMenusResponse>> Handle(GetMenusQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Menus.AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(m =>
                m.Name.ToLower().Contains(searchTerm) ||
                (m.Route != null && m.Route.ToLower().Contains(searchTerm)));
        }

        // Sort
        query = request.SortBy?.ToLower() switch
        {
            "name" => request.SortDirection == "desc" ? query.OrderByDescending(m => m.Name) : query.OrderBy(m => m.Name),
            "route" => request.SortDirection == "desc" ? query.OrderByDescending(m => m.Route) : query.OrderBy(m => m.Route),
            _ => query.OrderBy(m => m.Order)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var menus = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(m => new MenuDto(m.Id, m.Name, m.Route, m.Icon, m.ParentId, m.Order, m.IsActive))
            .ToListAsync(cancellationToken);

        var response = new GetMenusResponse(
            menus,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        );

        return Result.Success<GetMenusResponse>(response);
    }
}

// CreateMenu
public record CreateMenuCommand(string Name, string? Route, string? Icon, Guid? ParentId, int Order, bool IsActive) : IRequest<Result<MenuDto>>;

public class CreateMenuCommandValidator : AbstractValidator<CreateMenuCommand>
{
    public CreateMenuCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Order).GreaterThanOrEqualTo(0);
    }
}

public class CreateMenuCommandHandler : IRequestHandler<CreateMenuCommand, Result<MenuDto>>
{
    private readonly AuthorizationDbContext _context;

    public CreateMenuCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<MenuDto>> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = new Menu
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Route = request.Route,
            Icon = request.Icon,
            ParentId = request.ParentId,
            Order = request.Order,
            IsActive = request.IsActive
        };

        _context.Menus.Add(menu);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<MenuDto>(new MenuDto(menu.Id, menu.Name, menu.Route, menu.Icon, menu.ParentId, menu.Order, menu.IsActive));
    }
}

// UpdateMenu
public record UpdateMenuCommand(Guid Id, string Name, string? Route, string? Icon, Guid? ParentId, int Order, bool IsActive) : IRequest<Result<MenuDto>>;

public class UpdateMenuCommandValidator : AbstractValidator<UpdateMenuCommand>
{
    public UpdateMenuCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Order).GreaterThanOrEqualTo(0);
    }
}

public class UpdateMenuCommandHandler : IRequestHandler<UpdateMenuCommand, Result<MenuDto>>
{
    private readonly AuthorizationDbContext _context;

    public UpdateMenuCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<MenuDto>> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus.FindAsync(new object[] { request.Id }, cancellationToken);
        if (menu == null) return Result.Failure<MenuDto>("Menu not found");

        menu.Name = request.Name;
        menu.Route = request.Route;
        menu.Icon = request.Icon;
        menu.ParentId = request.ParentId;
        menu.Order = request.Order;
        menu.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<MenuDto>(new MenuDto(menu.Id, menu.Name, menu.Route, menu.Icon, menu.ParentId, menu.Order, menu.IsActive));
    }
}

// DeleteMenu
public record DeleteMenuCommand(Guid Id) : IRequest<Result<string>>;

public class DeleteMenuCommandHandler : IRequestHandler<DeleteMenuCommand, Result<string>>
{
    private readonly AuthorizationDbContext _context;

    public DeleteMenuCommandHandler(AuthorizationDbContext context) => _context = context;

    public async Task<Result<string>> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await _context.Menus.FindAsync(new object[] { request.Id }, cancellationToken);
        if (menu == null) return Result.Failure<string>("Menu not found");

        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success<string>("Menu deleted successfully");
    }
}
