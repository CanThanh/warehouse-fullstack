using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asset.Features.Reports;

// Dashboard Summary DTOs
public record AssetDashboardSummary(
    int TotalAssets,
    decimal TotalOriginalValue,
    decimal TotalCurrentValue,
    decimal TotalDepreciation,
    int ActiveAssets,
    int UnderRepairAssets,
    int DisposedAssets,
    int ExpiringWarrantyAssets,
    List<CategorySummary> TopCategories,
    List<DepartmentSummary> TopDepartments
);

public record CategorySummary(
    Guid Id,
    string Name,
    int AssetCount,
    decimal TotalValue
);

public record DepartmentSummary(
    Guid Id,
    string Name,
    int AssetCount,
    decimal TotalValue
);

// Get Dashboard Summary Query
public record GetAssetDashboardQuery() : IRequest<Result<AssetDashboardSummary>>;

public class GetAssetDashboardQueryHandler : IRequestHandler<GetAssetDashboardQuery, Result<AssetDashboardSummary>>
{
    private readonly AssetDbContext _context;

    public GetAssetDashboardQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AssetDashboardSummary>> Handle(GetAssetDashboardQuery request, CancellationToken cancellationToken)
    {
        var assets = _context.Assets.Where(a => !a.IsDeleted);

        var totalAssets = await assets.CountAsync(cancellationToken);
        var totalOriginalValue = await assets.SumAsync(a => a.OriginalValue, cancellationToken);
        var totalCurrentValue = await assets.SumAsync(a => a.CurrentValue, cancellationToken);
        var totalDepreciation = await assets.SumAsync(a => a.AccumulatedDepreciation, cancellationToken);

        var activeAssets = await assets.CountAsync(a => a.Status == AssetStatus.Active, cancellationToken);
        var underRepairAssets = await assets.CountAsync(a => a.Status == AssetStatus.UnderRepair, cancellationToken);
        var disposedAssets = await assets.CountAsync(a => a.Status == AssetStatus.Disposed, cancellationToken);

        var today = DateTime.Today;
        var thirtyDaysLater = today.AddDays(30);
        var expiringWarrantyAssets = await assets.CountAsync(a => 
            a.WarrantyEndDate.HasValue && a.WarrantyEndDate >= today && a.WarrantyEndDate <= thirtyDaysLater, cancellationToken);

        var topCategoriesData = await (
            from a in assets
            join c in _context.AssetCategories on a.CategoryId equals c.Id
            group a by new { a.CategoryId, c.Name } into g
            select new { 
                Id = g.Key.CategoryId, 
                Name = g.Key.Name, 
                Count = g.Count(), 
                TotalValue = g.Sum(a => a.CurrentValue) 
            }
        )
        .OrderByDescending(c => c.TotalValue)
        .Take(5)
        .ToListAsync(cancellationToken);

        var topCategories = topCategoriesData
            .Select(c => new CategorySummary(c.Id, c.Name, c.Count, c.TotalValue))
            .ToList();

        var topDepartmentsData = await (
            from a in assets
            join d in _context.Departments on a.DepartmentId equals d.Id
            group a by new { a.DepartmentId, d.Name } into g
            select new { 
                Id = g.Key.DepartmentId, 
                Name = g.Key.Name, 
                Count = g.Count(), 
                TotalValue = g.Sum(a => a.CurrentValue) 
            }
        )
        .OrderByDescending(d => d.TotalValue)
        .Take(5)
        .ToListAsync(cancellationToken);

        var topDepartments = topDepartmentsData
            .Select(d => new DepartmentSummary(d.Id, d.Name, d.Count, d.TotalValue))
            .ToList();

        return Result.Success(new AssetDashboardSummary(
            totalAssets, totalOriginalValue, totalCurrentValue, totalDepreciation,
            activeAssets, underRepairAssets, disposedAssets, expiringWarrantyAssets,
            topCategories, topDepartments
        ));
    }
}

// Depreciation Report
public record DepreciationReportItem(
    Guid AssetId,
    string AssetCode,
    string AssetName,
    string CategoryName,
    string DepartmentName,
    decimal OriginalValue,
    decimal AccumulatedDepreciation,
    decimal CurrentValue,
    int UsefulLifeMonths,
    int MonthsUsed,
    decimal MonthlyDepreciation,
    DateTime? DepreciationEndDate
);

public record GetDepreciationReportQuery(
    int? Year = null,
    Guid? CategoryId = null,
    Guid? DepartmentId = null
) : IRequest<Result<List<DepreciationReportItem>>>;

public class GetDepreciationReportQueryHandler : IRequestHandler<GetDepreciationReportQuery, Result<List<DepreciationReportItem>>>
{
    private readonly AssetDbContext _context;

    public GetDepreciationReportQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<DepreciationReportItem>>> Handle(GetDepreciationReportQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Assets
            .Where(a => !a.IsDeleted && a.Status == AssetStatus.Active)
            .Include(a => a.Category)
            .Include(a => a.Department)
            .AsQueryable();

        if (request.CategoryId.HasValue)
            query = query.Where(a => a.CategoryId == request.CategoryId.Value);

        if (request.DepartmentId.HasValue)
            query = query.Where(a => a.DepartmentId == request.DepartmentId.Value);

        var today = DateTime.Today;

        var items = await query
            .Select(a => new DepreciationReportItem(
                a.Id, a.Code, a.Name, a.Category.Name, a.Department.Name,
                a.OriginalValue, a.AccumulatedDepreciation, a.CurrentValue,
                a.UsefulLifeMonths,
                (int)((today - (a.UsageStartDate ?? a.AcquisitionDate)).TotalDays / 30),
                a.UsefulLifeMonths > 0 ? a.OriginalValue / a.UsefulLifeMonths : 0,
                a.DepreciationEndDate
            ))
            .OrderBy(a => a.AssetCode)
            .ToListAsync(cancellationToken);

        return Result.Success(items);
    }
}

// Asset Value Summary by Category
public record AssetValueByCategoryItem(
    Guid CategoryId,
    string CategoryCode,
    string CategoryName,
    int AssetCount,
    decimal TotalOriginalValue,
    decimal TotalCurrentValue,
    decimal TotalDepreciation,
    decimal DepreciationPercentage
);

public record GetAssetValueByCategoryQuery() : IRequest<Result<List<AssetValueByCategoryItem>>>;

public class GetAssetValueByCategoryQueryHandler : IRequestHandler<GetAssetValueByCategoryQuery, Result<List<AssetValueByCategoryItem>>>
{
    private readonly AssetDbContext _context;

    public GetAssetValueByCategoryQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<AssetValueByCategoryItem>>> Handle(GetAssetValueByCategoryQuery request, CancellationToken cancellationToken)
    {
        var assets = _context.Assets.Where(a => !a.IsDeleted);
        
        var items = await (
            from a in assets
            join c in _context.AssetCategories on a.CategoryId equals c.Id
            group a by new { a.CategoryId, c.Code, c.Name } into g
            select new AssetValueByCategoryItem(
                g.Key.CategoryId,
                g.Key.Code,
                g.Key.Name,
                g.Count(),
                g.Sum(a => a.OriginalValue),
                g.Sum(a => a.CurrentValue),
                g.Sum(a => a.AccumulatedDepreciation),
                g.Sum(a => a.OriginalValue) > 0 
                    ? (g.Sum(a => a.AccumulatedDepreciation) / g.Sum(a => a.OriginalValue)) * 100 
                    : 0
            )
        )
        .OrderByDescending(c => c.TotalOriginalValue)
        .ToListAsync(cancellationToken);

        return Result.Success(items);
    }
}

// Asset Value Summary by Department
public record AssetValueByDepartmentItem(
    Guid DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    int AssetCount,
    decimal TotalOriginalValue,
    decimal TotalCurrentValue
);

public record GetAssetValueByDepartmentQuery() : IRequest<Result<List<AssetValueByDepartmentItem>>>;

public class GetAssetValueByDepartmentQueryHandler : IRequestHandler<GetAssetValueByDepartmentQuery, Result<List<AssetValueByDepartmentItem>>>
{
    private readonly AssetDbContext _context;

    public GetAssetValueByDepartmentQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<AssetValueByDepartmentItem>>> Handle(GetAssetValueByDepartmentQuery request, CancellationToken cancellationToken)
    {
        var assets = _context.Assets.Where(a => !a.IsDeleted);
        
        var items = await (
            from a in assets
            join d in _context.Departments on a.DepartmentId equals d.Id
            group a by new { a.DepartmentId, d.Code, d.Name } into g
            select new AssetValueByDepartmentItem(
                g.Key.DepartmentId,
                g.Key.Code,
                g.Key.Name,
                g.Count(),
                g.Sum(a => a.OriginalValue),
                g.Sum(a => a.CurrentValue)
            )
        )
        .OrderByDescending(d => d.TotalOriginalValue)
        .ToListAsync(cancellationToken);

        return Result.Success(items);
    }
}
