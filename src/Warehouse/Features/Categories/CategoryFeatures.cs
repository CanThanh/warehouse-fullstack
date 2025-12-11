using MediatR;
using BuildingBlocks.Common;
using Warehouse.Data;
using Warehouse.Entities;
using Microsoft.EntityFrameworkCore;

namespace Warehouse.Features.Categories;

// Get Categories Query
public record GetCategoriesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null
) : IRequest<Result<GetCategoriesResponse>>;

public record GetCategoriesResponse(
    List<CategoryDto> Categories,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

public record CategoryDto(
    Guid Id,
    string Name,
    string? Description,
    Guid? ParentId,
    string? ParentName,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, Result<GetCategoriesResponse>>
{
    private readonly WarehouseDbContext _context;

    public GetCategoriesQueryHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetCategoriesResponse>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ProductCategories.Include(c => c.Parent).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(c => c.Name.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var categories = await query
            .OrderBy(c => c.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Description,
                c.ParentId,
                c.Parent != null ? c.Parent.Name : null,
                c.IsActive,
                c.CreatedAt,
                c.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetCategoriesResponse(
            categories,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        ));
    }
}

// Create Category Command
public record CreateCategoryCommand(
    string Name,
    string? Description,
    Guid? ParentId,
    bool IsActive = true
) : IRequest<Result<CategoryDto>>;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Result<CategoryDto>>
{
    private readonly WarehouseDbContext _context;

    public CreateCategoryCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CategoryDto>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new ProductCategory
        {
            Name = request.Name,
            Description = request.Description,
            ParentId = request.ParentId,
            IsActive = request.IsActive
        };

        _context.ProductCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await _context.ProductCategories.FindAsync(new object[] { request.ParentId.Value }, cancellationToken);
            parentName = parent?.Name;
        }

        return Result.Success(new CategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.ParentId,
            parentName,
            category.IsActive,
            category.CreatedAt,
            category.UpdatedAt
        ));
    }
}

// Update Category Command
public record UpdateCategoryCommand(
    Guid Id,
    string Name,
    string? Description,
    Guid? ParentId,
    bool IsActive
) : IRequest<Result<CategoryDto>>;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result<CategoryDto>>
{
    private readonly WarehouseDbContext _context;

    public UpdateCategoryCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CategoryDto>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.ProductCategories.FindAsync(new object[] { request.Id }, cancellationToken);
        if (category == null)
            return Result.Failure<CategoryDto>("Category not found");

        category.Name = request.Name;
        category.Description = request.Description;
        category.ParentId = request.ParentId;
        category.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await _context.ProductCategories.FindAsync(new object[] { request.ParentId.Value }, cancellationToken);
            parentName = parent?.Name;
        }

        return Result.Success(new CategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.ParentId,
            parentName,
            category.IsActive,
            category.CreatedAt,
            category.UpdatedAt
        ));
    }
}

// Delete Category Command
public record DeleteCategoryCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result<bool>>
{
    private readonly WarehouseDbContext _context;

    public DeleteCategoryCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.ProductCategories.FindAsync(new object[] { request.Id }, cancellationToken);
        if (category == null)
            return Result.Failure<bool>("Category not found");

        _context.ProductCategories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
