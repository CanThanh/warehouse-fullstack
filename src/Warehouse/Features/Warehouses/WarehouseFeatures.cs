using MediatR;
using BuildingBlocks.Common;
using Warehouse.Data;
using Warehouse.Entities;
using Microsoft.EntityFrameworkCore;

namespace Warehouse.Features.Warehouses;

// Get Warehouses Query
public record GetWarehousesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null
) : IRequest<Result<GetWarehousesResponse>>;

public record GetWarehousesResponse(
    List<WarehouseDto> Warehouses,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

public record WarehouseDto(
    Guid Id,
    string Name,
    string? Location,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public class GetWarehousesQueryHandler : IRequestHandler<GetWarehousesQuery, Result<GetWarehousesResponse>>
{
    private readonly WarehouseDbContext _context;

    public GetWarehousesQueryHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetWarehousesResponse>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Warehouses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(w => w.Name.Contains(request.SearchTerm) || 
                                     (w.Location != null && w.Location.Contains(request.SearchTerm)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var warehouses = await query
            .OrderBy(w => w.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(w => new WarehouseDto(
                w.Id,
                w.Name,
                w.Location,
                w.Description,
                w.IsActive,
                w.CreatedAt,
                w.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetWarehousesResponse(
            warehouses,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        ));
    }
}

// Get Warehouse By Id Query
public record GetWarehouseByIdQuery(Guid Id) : IRequest<Result<WarehouseDto>>;

public class GetWarehouseByIdQueryHandler : IRequestHandler<GetWarehouseByIdQuery, Result<WarehouseDto>>
{
    private readonly WarehouseDbContext _context;

    public GetWarehouseByIdQueryHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WarehouseDto>> Handle(GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses
            .Where(w => w.Id == request.Id)
            .Select(w => new WarehouseDto(
                w.Id,
                w.Name,
                w.Location,
                w.Description,
                w.IsActive,
                w.CreatedAt,
                w.UpdatedAt
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (warehouse == null)
            return Result.Failure<WarehouseDto>("Warehouse not found");

        return Result.Success(warehouse);
    }
}

// Create Warehouse Command
public record CreateWarehouseCommand(
    string Name,
    string? Location,
    string? Description,
    bool IsActive = true
) : IRequest<Result<WarehouseDto>>;

public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, Result<WarehouseDto>>
{
    private readonly WarehouseDbContext _context;

    public CreateWarehouseCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WarehouseDto>> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = new Entities.Warehouse
        {
            Name = request.Name,
            Location = request.Location,
            Description = request.Description,
            IsActive = request.IsActive
        };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new WarehouseDto(
            warehouse.Id,
            warehouse.Name,
            warehouse.Location,
            warehouse.Description,
            warehouse.IsActive,
            warehouse.CreatedAt,
            warehouse.UpdatedAt
        ));
    }
}

// Update Warehouse Command
public record UpdateWarehouseCommand(
    Guid Id,
    string Name,
    string? Location,
    string? Description,
    bool IsActive
) : IRequest<Result<WarehouseDto>>;

public class UpdateWarehouseCommandHandler : IRequestHandler<UpdateWarehouseCommand, Result<WarehouseDto>>
{
    private readonly WarehouseDbContext _context;

    public UpdateWarehouseCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<WarehouseDto>> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses.FindAsync(new object[] { request.Id }, cancellationToken);
        if (warehouse == null)
            return Result.Failure<WarehouseDto>("Warehouse not found");

        warehouse.Name = request.Name;
        warehouse.Location = request.Location;
        warehouse.Description = request.Description;
        warehouse.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(new WarehouseDto(
            warehouse.Id,
            warehouse.Name,
            warehouse.Location,
            warehouse.Description,
            warehouse.IsActive,
            warehouse.CreatedAt,
            warehouse.UpdatedAt
        ));
    }
}

// Delete Warehouse Command
public record DeleteWarehouseCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteWarehouseCommandHandler : IRequestHandler<DeleteWarehouseCommand, Result<bool>>
{
    private readonly WarehouseDbContext _context;

    public DeleteWarehouseCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses.FindAsync(new object[] { request.Id }, cancellationToken);
        if (warehouse == null)
            return Result.Failure<bool>("Warehouse not found");

        _context.Warehouses.Remove(warehouse);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
