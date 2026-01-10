using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asset.Features.Warranty;

// DTOs
public record WarrantyClaimDto(
    Guid Id,
    Guid AssetId,
    string AssetCode,
    string AssetName,
    string ClaimNumber,
    DateTime ClaimDate,
    string IssueDescription,
    WarrantyClaimStatus Status,
    string? Resolution,
    DateTime? ResolvedDate,
    string? ServiceProvider,
    string? ContactPerson,
    string? ContactPhone,
    decimal Cost,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record GetWarrantyClaimsResponse(
    List<WarrantyClaimDto> Claims,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// Get Warranty Claims Query
public record GetWarrantyClaimsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    Guid? AssetId = null,
    WarrantyClaimStatus? Status = null
) : IRequest<Result<GetWarrantyClaimsResponse>>;

public class GetWarrantyClaimsQueryHandler : IRequestHandler<GetWarrantyClaimsQuery, Result<GetWarrantyClaimsResponse>>
{
    private readonly AssetDbContext _context;

    public GetWarrantyClaimsQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetWarrantyClaimsResponse>> Handle(GetWarrantyClaimsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.AssetWarrantyClaims
            .Include(w => w.Asset)
            .AsQueryable();

        if (request.AssetId.HasValue)
            query = query.Where(w => w.AssetId == request.AssetId.Value);

        if (request.Status.HasValue)
            query = query.Where(w => w.Status == request.Status.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(w => 
                w.ClaimNumber.Contains(request.SearchTerm) || 
                w.IssueDescription.Contains(request.SearchTerm) ||
                w.Asset.Name.Contains(request.SearchTerm) ||
                w.Asset.Code.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var claims = await query
            .OrderByDescending(w => w.ClaimDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(w => new WarrantyClaimDto(
                w.Id, w.AssetId, w.Asset.Code, w.Asset.Name, w.ClaimNumber, w.ClaimDate,
                w.IssueDescription, w.Status, w.Resolution, w.ResolvedDate,
                w.ServiceProvider, w.ContactPerson, w.ContactPhone, w.Cost, w.Notes,
                w.CreatedAt, w.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetWarrantyClaimsResponse(claims, totalCount, request.PageNumber, request.PageSize, totalPages));
    }
}

// Create Warranty Claim Command
public record CreateWarrantyClaimCommand(
    Guid AssetId,
    string IssueDescription,
    string? ServiceProvider,
    string? ContactPerson,
    string? ContactPhone,
    string? Notes
) : IRequest<Result<WarrantyClaimDto>>;

public class CreateWarrantyClaimCommandHandler : IRequestHandler<CreateWarrantyClaimCommand, Result<WarrantyClaimDto>>
{
    private readonly AssetDbContext _context;

    public CreateWarrantyClaimCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WarrantyClaimDto>> Handle(CreateWarrantyClaimCommand request, CancellationToken cancellationToken)
    {
        var asset = await _context.Assets.FindAsync(new object[] { request.AssetId }, cancellationToken);
        if (asset == null || asset.IsDeleted)
            return Result.Failure<WarrantyClaimDto>("Asset not found");

        // Check if asset is still under warranty
        if (asset.WarrantyEndDate.HasValue && asset.WarrantyEndDate < DateTime.Today)
            return Result.Failure<WarrantyClaimDto>("Asset warranty has expired");

        // Generate claim number
        var year = DateTime.Now.Year;
        var count = await _context.AssetWarrantyClaims.CountAsync(w => w.ClaimDate.Year == year, cancellationToken);
        var claimNumber = $"WC-{year}-{(count + 1):D4}";

        var claim = new AssetWarrantyClaim
        {
            AssetId = request.AssetId,
            ClaimNumber = claimNumber,
            ClaimDate = DateTime.Today,
            IssueDescription = request.IssueDescription,
            Status = WarrantyClaimStatus.Pending,
            ServiceProvider = request.ServiceProvider,
            ContactPerson = request.ContactPerson,
            ContactPhone = request.ContactPhone,
            Notes = request.Notes
        };

        _context.AssetWarrantyClaims.Add(claim);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new WarrantyClaimDto(
            claim.Id, claim.AssetId, asset.Code, asset.Name, claim.ClaimNumber, claim.ClaimDate,
            claim.IssueDescription, claim.Status, claim.Resolution, claim.ResolvedDate,
            claim.ServiceProvider, claim.ContactPerson, claim.ContactPhone, claim.Cost, claim.Notes,
            claim.CreatedAt, claim.UpdatedAt
        ));
    }
}

// Update Warranty Claim Command
public record UpdateWarrantyClaimCommand(
    Guid Id,
    WarrantyClaimStatus Status,
    string? Resolution,
    DateTime? ResolvedDate,
    string? ServiceProvider,
    string? ContactPerson,
    string? ContactPhone,
    decimal Cost,
    string? Notes
) : IRequest<Result<WarrantyClaimDto>>;

public class UpdateWarrantyClaimCommandHandler : IRequestHandler<UpdateWarrantyClaimCommand, Result<WarrantyClaimDto>>
{
    private readonly AssetDbContext _context;

    public UpdateWarrantyClaimCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WarrantyClaimDto>> Handle(UpdateWarrantyClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await _context.AssetWarrantyClaims
            .Include(w => w.Asset)
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        if (claim == null)
            return Result.Failure<WarrantyClaimDto>("Warranty claim not found");

        claim.Status = request.Status;
        claim.Resolution = request.Resolution;
        claim.ResolvedDate = request.ResolvedDate;
        claim.ServiceProvider = request.ServiceProvider;
        claim.ContactPerson = request.ContactPerson;
        claim.ContactPhone = request.ContactPhone;
        claim.Cost = request.Cost;
        claim.Notes = request.Notes;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new WarrantyClaimDto(
            claim.Id, claim.AssetId, claim.Asset.Code, claim.Asset.Name, claim.ClaimNumber, claim.ClaimDate,
            claim.IssueDescription, claim.Status, claim.Resolution, claim.ResolvedDate,
            claim.ServiceProvider, claim.ContactPerson, claim.ContactPhone, claim.Cost, claim.Notes,
            claim.CreatedAt, claim.UpdatedAt
        ));
    }
}

// Get Assets with Expiring Warranty Query
public record GetExpiringWarrantyAssetsQuery(
    int DaysUntilExpiry = 30,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<Result<GetExpiringWarrantyAssetsResponse>>;

public record ExpiringWarrantyAssetDto(
    Guid Id,
    string Code,
    string Name,
    string CategoryName,
    string DepartmentName,
    DateTime? WarrantyEndDate,
    int DaysRemaining
);

public record GetExpiringWarrantyAssetsResponse(
    List<ExpiringWarrantyAssetDto> Assets,
    int TotalCount
);

public class GetExpiringWarrantyAssetsQueryHandler : IRequestHandler<GetExpiringWarrantyAssetsQuery, Result<GetExpiringWarrantyAssetsResponse>>
{
    private readonly AssetDbContext _context;

    public GetExpiringWarrantyAssetsQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetExpiringWarrantyAssetsResponse>> Handle(GetExpiringWarrantyAssetsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        var expiryDate = today.AddDays(request.DaysUntilExpiry);

        var query = _context.Assets
            .Where(a => !a.IsDeleted && a.WarrantyEndDate.HasValue && a.WarrantyEndDate >= today && a.WarrantyEndDate <= expiryDate)
            .Include(a => a.Category)
            .Include(a => a.Department);

        var totalCount = await query.CountAsync(cancellationToken);

        var assets = await query
            .OrderBy(a => a.WarrantyEndDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new ExpiringWarrantyAssetDto(
                a.Id, a.Code, a.Name, a.Category.Name, a.Department.Name,
                a.WarrantyEndDate, 
                a.WarrantyEndDate.HasValue ? (a.WarrantyEndDate.Value - today).Days : 0
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetExpiringWarrantyAssetsResponse(assets, totalCount));
    }
}
