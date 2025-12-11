using MediatR;
using BuildingBlocks.Common;
using Warehouse.Data;
using Warehouse.Entities;
using Microsoft.EntityFrameworkCore;

namespace Warehouse.Features.Products;

// Get Products Query
public record GetProductsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    Guid? CategoryId = null
) : IRequest<Result<GetProductsResponse>>;

public record GetProductsResponse(
    List<ProductDto> Products,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

public record ProductDto(
    Guid Id,
    string SKU,
    string Name,
    string? Description,
    Guid CategoryId,
    string? CategoryName,
    decimal UnitPrice,
    string? Unit,
    string? Barcode,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, Result<GetProductsResponse>>
{
    private readonly WarehouseDbContext _context;

    public GetProductsQueryHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetProductsResponse>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(p => p.Name.Contains(request.SearchTerm) || 
                                     p.SKU.Contains(request.SearchTerm));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == request.CategoryId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var products = await query
            .OrderBy(p => p.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductDto(
                p.Id,
                p.SKU,
                p.Name,
                p.Description,
                p.CategoryId,
                p.Category.Name,
                p.UnitPrice,
                p.Unit,
                p.Barcode,
                p.IsActive,
                p.CreatedAt,
                p.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetProductsResponse(
            products,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        ));
    }
}

// Get Product By Id Query
public record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly WarehouseDbContext _context;

    public GetProductByIdQueryHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductDto(
                p.Id,
                p.SKU,
                p.Name,
                p.Description,
                p.CategoryId,
                p.Category.Name,
                p.UnitPrice,
                p.Unit,
                p.Barcode,
                p.IsActive,
                p.CreatedAt,
                p.UpdatedAt
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (product == null)
            return Result.Failure<ProductDto>("Product not found");

        return Result.Success(product);
    }
}

// Create Product Command
public record CreateProductCommand(
    string SKU,
    string Name,
    string? Description,
    Guid CategoryId,
    decimal UnitPrice,
    string? Unit,
    string? Barcode,
    bool IsActive = true
) : IRequest<Result<ProductDto>>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly WarehouseDbContext _context;

    public CreateProductCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            SKU = request.SKU,
            Name = request.Name,
            Description = request.Description,
            CategoryId = request.CategoryId,
            UnitPrice = request.UnitPrice,
            Unit = request.Unit,
            Barcode = request.Barcode,
            IsActive = request.IsActive
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        var category = await _context.ProductCategories.FindAsync(new object[] { request.CategoryId }, cancellationToken);

        return Result.Success(new ProductDto(
            product.Id,
            product.SKU,
            product.Name,
            product.Description,
            product.CategoryId,
            category?.Name,
            product.UnitPrice,
            product.Unit,
            product.Barcode,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt
        ));
    }
}

// Update Product Command
public record UpdateProductCommand(
    Guid Id,
    string SKU,
    string Name,
    string? Description,
    Guid CategoryId,
    decimal UnitPrice,
    string? Unit,
    string? Barcode,
    bool IsActive
) : IRequest<Result<ProductDto>>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<ProductDto>>
{
    private readonly WarehouseDbContext _context;

    public UpdateProductCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        if (product == null)
            return Result.Failure<ProductDto>("Product not found");

        product.SKU = request.SKU;
        product.Name = request.Name;
        product.Description = request.Description;
        product.CategoryId = request.CategoryId;
        product.UnitPrice = request.UnitPrice;
        product.Unit = request.Unit;
        product.Barcode = request.Barcode;
        product.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        var category = await _context.ProductCategories.FindAsync(new object[] { request.CategoryId }, cancellationToken);

        return Result.Success(new ProductDto(
            product.Id,
            product.SKU,
            product.Name,
            product.Description,
            product.CategoryId,
            category?.Name,
            product.UnitPrice,
            product.Unit,
            product.Barcode,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt
        ));
    }
}

// Delete Product Command
public record DeleteProductCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result<bool>>
{
    private readonly WarehouseDbContext _context;

    public DeleteProductCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);
        if (product == null)
            return Result.Failure<bool>("Product not found");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
