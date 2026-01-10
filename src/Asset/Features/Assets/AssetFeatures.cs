using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asset.Features.Assets;

// DTOs
public record AssetDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid CategoryId,
    string? CategoryName,
    Guid DepartmentId,
    string? DepartmentName,
    decimal OriginalValue,
    decimal CurrentValue,
    decimal AccumulatedDepreciation,
    DateTime AcquisitionDate,
    DateTime? UsageStartDate,
    string? SerialNumber,
    string? Model,
    string? Manufacturer,
    string? Location,
    AssetStatus Status,
    int UsefulLifeMonths,
    DepreciationMethod DepreciationMethod,
    decimal DepreciationRate,
    int Quantity,
    string? Unit,
    string? Barcode,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record GetAssetsResponse(
    List<AssetDto> Assets,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// Get Assets Query
public record GetAssetsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    Guid? CategoryId = null,
    Guid? DepartmentId = null,
    AssetStatus? Status = null
) : IRequest<Result<GetAssetsResponse>>;

public class GetAssetsQueryHandler : IRequestHandler<GetAssetsQuery, Result<GetAssetsResponse>>
{
    private readonly AssetDbContext _context;

    public GetAssetsQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetAssetsResponse>> Handle(GetAssetsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Assets
            .Where(a => !a.IsDeleted)
            .Include(a => a.Category)
            .Include(a => a.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(a => a.Name.Contains(request.SearchTerm) 
                || a.Code.Contains(request.SearchTerm)
                || (a.SerialNumber != null && a.SerialNumber.Contains(request.SearchTerm)));
        }

        if (request.CategoryId.HasValue)
            query = query.Where(a => a.CategoryId == request.CategoryId.Value);

        if (request.DepartmentId.HasValue)
            query = query.Where(a => a.DepartmentId == request.DepartmentId.Value);

        if (request.Status.HasValue)
            query = query.Where(a => a.Status == request.Status.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var assets = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AssetDto(
                a.Id, a.Code, a.Name, a.Description,
                a.CategoryId, a.Category.Name,
                a.DepartmentId, a.Department.Name,
                a.OriginalValue, a.CurrentValue, a.AccumulatedDepreciation,
                a.AcquisitionDate, a.UsageStartDate,
                a.SerialNumber, a.Model, a.Manufacturer, a.Location,
                a.Status, a.UsefulLifeMonths, a.DepreciationMethod, a.DepreciationRate,
                a.Quantity, a.Unit, a.Barcode,
                a.CreatedAt, a.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetAssetsResponse(assets, totalCount, request.PageNumber, request.PageSize, totalPages));
    }
}

// Get Asset By Id Query
public record GetAssetByIdQuery(Guid Id) : IRequest<Result<AssetDto>>;

public class GetAssetByIdQueryHandler : IRequestHandler<GetAssetByIdQuery, Result<AssetDto>>
{
    private readonly AssetDbContext _context;

    public GetAssetByIdQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetDto>> Handle(GetAssetByIdQuery request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets
            .Include(a => a.Category)
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => a.Id == request.Id && !a.IsDeleted, cancellationToken);

        if (asset == null)
            return Result.Failure<AssetDto>("Asset not found");

        return Result.Success(new AssetDto(
            asset.Id, asset.Code, asset.Name, asset.Description,
            asset.CategoryId, asset.Category.Name,
            asset.DepartmentId, asset.Department.Name,
            asset.OriginalValue, asset.CurrentValue, asset.AccumulatedDepreciation,
            asset.AcquisitionDate, asset.UsageStartDate,
            asset.SerialNumber, asset.Model, asset.Manufacturer, asset.Location,
            asset.Status, asset.UsefulLifeMonths, asset.DepreciationMethod, asset.DepreciationRate,
            asset.Quantity, asset.Unit, asset.Barcode,
            asset.CreatedAt, asset.UpdatedAt
        ));
    }
}

// Create Asset Command
public record CreateAssetCommand(
    string Code,
    string Name,
    string? Description,
    Guid CategoryId,
    Guid DepartmentId,
    decimal OriginalValue,
    DateTime AcquisitionDate,
    DateTime? UsageStartDate,
    string? SerialNumber,
    string? Model,
    string? Manufacturer,
    string? Supplier,
    string? InvoiceNumber,
    DateTime? InvoiceDate,
    string? Location,
    AssetStatus Status,
    int UsefulLifeMonths,
    DepreciationMethod DepreciationMethod,
    decimal DepreciationRate,
    int Quantity,
    string? Unit,
    string? FundingSource,
    int WarrantyMonths,
    string? Barcode,
    string? ImageUrl,
    string? Notes
) : IRequest<Result<AssetDto>>;

public class CreateAssetCommandHandler : IRequestHandler<CreateAssetCommand, Result<AssetDto>>
{
    private readonly AssetDbContext _context;

    public CreateAssetCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetDto>> Handle(CreateAssetCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Assets.AnyAsync(a => a.Code == request.Code && !a.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<AssetDto>("Asset code already exists");

        var category = await _context.AssetCategories.FindAsync(new object[] { request.CategoryId }, cancellationToken);
        if (category == null || category.IsDeleted)
            return Result.Failure<AssetDto>("Category not found");

        var department = await _context.Departments.FindAsync(new object[] { request.DepartmentId }, cancellationToken);
        if (department == null || department.IsDeleted)
            return Result.Failure<AssetDto>("Department not found");

        var asset = new Entities.Asset
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            CategoryId = request.CategoryId,
            DepartmentId = request.DepartmentId,
            OriginalValue = request.OriginalValue,
            CurrentValue = request.OriginalValue, // Initially same as original
            AccumulatedDepreciation = 0,
            AcquisitionDate = request.AcquisitionDate,
            UsageStartDate = request.UsageStartDate ?? request.AcquisitionDate,
            SerialNumber = request.SerialNumber,
            Model = request.Model,
            Manufacturer = request.Manufacturer,
            Supplier = request.Supplier,
            InvoiceNumber = request.InvoiceNumber,
            InvoiceDate = request.InvoiceDate,
            Location = request.Location,
            Status = request.Status,
            UsefulLifeMonths = request.UsefulLifeMonths,
            DepreciationMethod = request.DepreciationMethod,
            DepreciationRate = request.DepreciationRate,
            Quantity = request.Quantity,
            Unit = request.Unit,
            FundingSource = request.FundingSource,
            WarrantyMonths = request.WarrantyMonths,
            WarrantyEndDate = request.WarrantyMonths > 0 ? request.AcquisitionDate.AddMonths(request.WarrantyMonths) : null,
            DepreciationEndDate = (request.UsageStartDate ?? request.AcquisitionDate).AddMonths(request.UsefulLifeMonths),
            Barcode = request.Barcode,
            ImageUrl = request.ImageUrl,
            Notes = request.Notes
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new AssetDto(
            asset.Id, asset.Code, asset.Name, asset.Description,
            asset.CategoryId, category.Name,
            asset.DepartmentId, department.Name,
            asset.OriginalValue, asset.CurrentValue, asset.AccumulatedDepreciation,
            asset.AcquisitionDate, asset.UsageStartDate,
            asset.SerialNumber, asset.Model, asset.Manufacturer, asset.Location,
            asset.Status, asset.UsefulLifeMonths, asset.DepreciationMethod, asset.DepreciationRate,
            asset.Quantity, asset.Unit, asset.Barcode,
            asset.CreatedAt, asset.UpdatedAt
        ));
    }
}

// Update Asset Command
public record UpdateAssetCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid CategoryId,
    Guid DepartmentId,
    decimal OriginalValue,
    DateTime AcquisitionDate,
    DateTime? UsageStartDate,
    string? SerialNumber,
    string? Model,
    string? Manufacturer,
    string? Supplier,
    string? InvoiceNumber,
    DateTime? InvoiceDate,
    string? Location,
    AssetStatus Status,
    int UsefulLifeMonths,
    DepreciationMethod DepreciationMethod,
    decimal DepreciationRate,
    int Quantity,
    string? Unit,
    string? FundingSource,
    int WarrantyMonths,
    string? Barcode,
    string? ImageUrl,
    string? Notes
) : IRequest<Result<AssetDto>>;

public class UpdateAssetCommandHandler : IRequestHandler<UpdateAssetCommand, Result<AssetDto>>
{
    private readonly AssetDbContext _context;

    public UpdateAssetCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetDto>> Handle(UpdateAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets
            .Include(a => a.Category)
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => a.Id == request.Id && !a.IsDeleted, cancellationToken);

        if (asset == null)
            return Result.Failure<AssetDto>("Asset not found");

        var exists = await _context.Assets.AnyAsync(a => a.Code == request.Code && a.Id != request.Id && !a.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<AssetDto>("Asset code already exists");

        asset.Code = request.Code;
        asset.Name = request.Name;
        asset.Description = request.Description;
        asset.CategoryId = request.CategoryId;
        asset.DepartmentId = request.DepartmentId;
        asset.OriginalValue = request.OriginalValue;
        asset.AcquisitionDate = request.AcquisitionDate;
        asset.UsageStartDate = request.UsageStartDate;
        asset.SerialNumber = request.SerialNumber;
        asset.Model = request.Model;
        asset.Manufacturer = request.Manufacturer;
        asset.Supplier = request.Supplier;
        asset.InvoiceNumber = request.InvoiceNumber;
        asset.InvoiceDate = request.InvoiceDate;
        asset.Location = request.Location;
        asset.Status = request.Status;
        asset.UsefulLifeMonths = request.UsefulLifeMonths;
        asset.DepreciationMethod = request.DepreciationMethod;
        asset.DepreciationRate = request.DepreciationRate;
        asset.Quantity = request.Quantity;
        asset.Unit = request.Unit;
        asset.FundingSource = request.FundingSource;
        asset.WarrantyMonths = request.WarrantyMonths;
        asset.WarrantyEndDate = request.WarrantyMonths > 0 ? request.AcquisitionDate.AddMonths(request.WarrantyMonths) : null;
        asset.Barcode = request.Barcode;
        asset.ImageUrl = request.ImageUrl;
        asset.Notes = request.Notes;

        await _context.SaveChangesAsync(cancellationToken);

        var category = await _context.AssetCategories.FindAsync(new object[] { request.CategoryId }, cancellationToken);
        var department = await _context.Departments.FindAsync(new object[] { request.DepartmentId }, cancellationToken);

        return Result.Success(new AssetDto(
            asset.Id, asset.Code, asset.Name, asset.Description,
            asset.CategoryId, category?.Name,
            asset.DepartmentId, department?.Name,
            asset.OriginalValue, asset.CurrentValue, asset.AccumulatedDepreciation,
            asset.AcquisitionDate, asset.UsageStartDate,
            asset.SerialNumber, asset.Model, asset.Manufacturer, asset.Location,
            asset.Status, asset.UsefulLifeMonths, asset.DepreciationMethod, asset.DepreciationRate,
            asset.Quantity, asset.Unit, asset.Barcode,
            asset.CreatedAt, asset.UpdatedAt
        ));
    }
}

// Delete Asset Command
public record DeleteAssetCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand, Result<bool>>
{
    private readonly AssetDbContext _context;

    public DeleteAssetCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets.FindAsync(new object[] { request.Id }, cancellationToken);
        if (asset == null || asset.IsDeleted)
            return Result.Failure<bool>("Asset not found");

        asset.IsDeleted = true;
        asset.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
