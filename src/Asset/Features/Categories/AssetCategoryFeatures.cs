using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asset.Features.Categories;

// DTOs
public record AssetCategoryDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid? ParentId,
    string? ParentName,
    int DefaultUsefulLifeMonths,
    DepreciationMethod DefaultDepreciationMethod,
    decimal DepreciationRate,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record GetAssetCategoriesResponse(
    List<AssetCategoryDto> Categories,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// Get Categories Query
public record GetAssetCategoriesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null
) : IRequest<Result<GetAssetCategoriesResponse>>;

public class GetAssetCategoriesQueryHandler : IRequestHandler<GetAssetCategoriesQuery, Result<GetAssetCategoriesResponse>>
{
    private readonly AssetDbContext _context;

    public GetAssetCategoriesQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetAssetCategoriesResponse>> Handle(GetAssetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.AssetCategories
            .Where(c => !c.IsDeleted)
            .Include(c => c.Parent)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(c => c.Name.Contains(request.SearchTerm) || c.Code.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var categories = await query
            .OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new AssetCategoryDto(
                c.Id, c.Code, c.Name, c.Description, c.ParentId,
                c.Parent != null ? c.Parent.Name : null,
                c.DefaultUsefulLifeMonths, c.DefaultDepreciationMethod, c.DepreciationRate,
                c.DisplayOrder, c.IsActive, c.CreatedAt, c.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetAssetCategoriesResponse(categories, totalCount, request.PageNumber, request.PageSize, totalPages));
    }
}

// Create Category Command
public record CreateAssetCategoryCommand(
    string Code,
    string Name,
    string? Description,
    Guid? ParentId,
    int DefaultUsefulLifeMonths = 60,
    DepreciationMethod DefaultDepreciationMethod = DepreciationMethod.StraightLine,
    decimal DepreciationRate = 0,
    int DisplayOrder = 0,
    bool IsActive = true
) : IRequest<Result<AssetCategoryDto>>;

public class CreateAssetCategoryCommandHandler : IRequestHandler<CreateAssetCategoryCommand, Result<AssetCategoryDto>>
{
    private readonly AssetDbContext _context;

    public CreateAssetCategoryCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetCategoryDto>> Handle(CreateAssetCategoryCommand request, CancellationToken cancellationToken)
    {
        // Check for duplicate code
        var exists = await _context.AssetCategories.AnyAsync(c => c.Code == request.Code && !c.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<AssetCategoryDto>("Category code already exists");

        var category = new AssetCategory
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            ParentId = request.ParentId,
            DefaultUsefulLifeMonths = request.DefaultUsefulLifeMonths,
            DefaultDepreciationMethod = request.DefaultDepreciationMethod,
            DepreciationRate = request.DepreciationRate,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };

        _context.AssetCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await _context.AssetCategories.FindAsync(new object[] { request.ParentId.Value }, cancellationToken);
            parentName = parent?.Name;
        }

        return Result.Success(new AssetCategoryDto(
            category.Id, category.Code, category.Name, category.Description, category.ParentId, parentName,
            category.DefaultUsefulLifeMonths, category.DefaultDepreciationMethod, category.DepreciationRate,
            category.DisplayOrder, category.IsActive, category.CreatedAt, category.UpdatedAt
        ));
    }
}

// Update Category Command
public record UpdateAssetCategoryCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid? ParentId,
    int DefaultUsefulLifeMonths,
    DepreciationMethod DefaultDepreciationMethod,
    decimal DepreciationRate,
    int DisplayOrder,
    bool IsActive
) : IRequest<Result<AssetCategoryDto>>;

public class UpdateAssetCategoryCommandHandler : IRequestHandler<UpdateAssetCategoryCommand, Result<AssetCategoryDto>>
{
    private readonly AssetDbContext _context;

    public UpdateAssetCategoryCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetCategoryDto>> Handle(UpdateAssetCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.AssetCategories.FindAsync(new object[] { request.Id }, cancellationToken);
        if (category == null || category.IsDeleted)
            return Result.Failure<AssetCategoryDto>("Category not found");

        // Check for duplicate code (excluding self)
        var exists = await _context.AssetCategories.AnyAsync(c => c.Code == request.Code && c.Id != request.Id && !c.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<AssetCategoryDto>("Category code already exists");

        category.Code = request.Code;
        category.Name = request.Name;
        category.Description = request.Description;
        category.ParentId = request.ParentId;
        category.DefaultUsefulLifeMonths = request.DefaultUsefulLifeMonths;
        category.DefaultDepreciationMethod = request.DefaultDepreciationMethod;
        category.DepreciationRate = request.DepreciationRate;
        category.DisplayOrder = request.DisplayOrder;
        category.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await _context.AssetCategories.FindAsync(new object[] { request.ParentId.Value }, cancellationToken);
            parentName = parent?.Name;
        }

        return Result.Success(new AssetCategoryDto(
            category.Id, category.Code, category.Name, category.Description, category.ParentId, parentName,
            category.DefaultUsefulLifeMonths, category.DefaultDepreciationMethod, category.DepreciationRate,
            category.DisplayOrder, category.IsActive, category.CreatedAt, category.UpdatedAt
        ));
    }
}

// Delete Category Command
public record DeleteAssetCategoryCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteAssetCategoryCommandHandler : IRequestHandler<DeleteAssetCategoryCommand, Result<bool>>
{
    private readonly AssetDbContext _context;

    public DeleteAssetCategoryCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteAssetCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.AssetCategories.FindAsync(new object[] { request.Id }, cancellationToken);
        if (category == null || category.IsDeleted)
            return Result.Failure<bool>("Category not found");

        // Check if category has assets
        var hasAssets = await _context.Assets.AnyAsync(a => a.CategoryId == request.Id && !a.IsDeleted, cancellationToken);
        if (hasAssets)
            return Result.Failure<bool>("Cannot delete category with existing assets");

        // Soft delete
        category.IsDeleted = true;
        category.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
