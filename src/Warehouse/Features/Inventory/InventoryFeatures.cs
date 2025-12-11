using MediatR;
using BuildingBlocks.Common;
using Warehouse.Data;
using Warehouse.Entities;
using Microsoft.EntityFrameworkCore;

namespace Warehouse.Features.Inventory;

// Get Inventory Query
public record GetInventoryQuery(
    int PageNumber = 1,
    int PageSize = 10,
    Guid? WarehouseId = null,
    string? SearchTerm = null
) : IRequest<Result<GetInventoryResponse>>;

public record GetInventoryResponse(
    List<InventoryDto> Inventories,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

public record InventoryDto(
    Guid Id,
    Guid WarehouseId,
    string WarehouseName,
    Guid ProductId,
    string ProductName,
    string ProductSku,
    decimal Quantity,
    decimal MinQuantity,
    decimal MaxQuantity
);

public class GetInventoryQueryHandler : IRequestHandler<GetInventoryQuery, Result<GetInventoryResponse>>
{
    private readonly WarehouseDbContext _context;

    public GetInventoryQueryHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetInventoryResponse>> Handle(GetInventoryQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Inventories
            .Include(i => i.Warehouse)
            .Include(i => i.Product)
            .AsQueryable();

        if (request.WarehouseId.HasValue)
        {
            query = query.Where(i => i.WarehouseId == request.WarehouseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(i => i.Product.Name.Contains(request.SearchTerm) || 
                                     i.Product.SKU.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var inventories = await query
            .OrderBy(i => i.Product.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(i => new InventoryDto(
                i.Id,
                i.WarehouseId,
                i.Warehouse.Name,
                i.ProductId,
                i.Product.Name,
                i.Product.SKU,
                i.Quantity,
                i.MinQuantity,
                i.MaxQuantity
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetInventoryResponse(
            inventories,
            totalCount,
            request.PageNumber,
            request.PageSize,
            totalPages
        ));
    }
}

// Stock In Command
public record StockInCommand(
    Guid ProductId,
    Guid WarehouseId,
    decimal Quantity,
    string? Notes
) : IRequest<Result<bool>>;

public class StockInCommandHandler : IRequestHandler<StockInCommand, Result<bool>>
{
    private readonly WarehouseDbContext _context;

    public StockInCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(StockInCommand request, CancellationToken cancellationToken)
    {
        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.WarehouseId == request.WarehouseId, cancellationToken);

        var quantityBefore = inventory?.Quantity ?? 0;

        if (inventory == null)
        {
            inventory = new Entities.Inventory
            {
                ProductId = request.ProductId,
                WarehouseId = request.WarehouseId,
                Quantity = request.Quantity,
                MinQuantity = 0,
                MaxQuantity = 0
            };
            _context.Inventories.Add(inventory);
        }
        else
        {
            inventory.Quantity += request.Quantity;
        }

        var transaction = new InventoryTransaction
        {
            ProductId = request.ProductId,
            WarehouseId = request.WarehouseId,
            Type = TransactionType.StockIn,
            Quantity = request.Quantity,
            QuantityBefore = quantityBefore,
            QuantityAfter = inventory.Quantity,
            Notes = request.Notes
        };

        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}

// Stock Out Command
public record StockOutCommand(
    Guid ProductId,
    Guid WarehouseId,
    decimal Quantity,
    string? Notes
) : IRequest<Result<bool>>;

public class StockOutCommandHandler : IRequestHandler<StockOutCommand, Result<bool>>
{
    private readonly WarehouseDbContext _context;

    public StockOutCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(StockOutCommand request, CancellationToken cancellationToken)
    {
        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.WarehouseId == request.WarehouseId, cancellationToken);

        if (inventory == null || inventory.Quantity < request.Quantity)
        {
            return Result.Failure<bool>("Insufficient stock");
        }

        var quantityBefore = inventory.Quantity;
        inventory.Quantity -= request.Quantity;

        var transaction = new InventoryTransaction
        {
            ProductId = request.ProductId,
            WarehouseId = request.WarehouseId,
            Type = TransactionType.StockOut,
            Quantity = request.Quantity,
            QuantityBefore = quantityBefore,
            QuantityAfter = inventory.Quantity,
            Notes = request.Notes
        };

        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}

// Transfer Stock Command
public record TransferStockCommand(
    Guid ProductId,
    Guid FromWarehouseId,
    Guid ToWarehouseId,
    decimal Quantity,
    string? Notes
) : IRequest<Result<bool>>;

public class TransferStockCommandHandler : IRequestHandler<TransferStockCommand, Result<bool>>
{
    private readonly WarehouseDbContext _context;

    public TransferStockCommandHandler(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(TransferStockCommand request, CancellationToken cancellationToken)
    {
        var fromInventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.WarehouseId == request.FromWarehouseId, cancellationToken);

        if (fromInventory == null || fromInventory.Quantity < request.Quantity)
        {
            return Result.Failure<bool>("Insufficient stock in source warehouse");
        }

        var toInventory = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == request.ProductId && i.WarehouseId == request.ToWarehouseId, cancellationToken);

        var fromQuantityBefore = fromInventory.Quantity;
        fromInventory.Quantity -= request.Quantity;

        if (toInventory == null)
        {
            toInventory = new Entities.Inventory
            {
                ProductId = request.ProductId,
                WarehouseId = request.ToWarehouseId,
                Quantity = request.Quantity,
                MinQuantity = 0,
                MaxQuantity = 0
            };
            _context.Inventories.Add(toInventory);
        }
        else
        {
            toInventory.Quantity += request.Quantity;
        }

        var transaction = new InventoryTransaction
        {
            ProductId = request.ProductId,
            WarehouseId = request.FromWarehouseId,
            DestinationWarehouseId = request.ToWarehouseId,
            Type = TransactionType.Transfer,
            Quantity = request.Quantity,
            QuantityBefore = fromQuantityBefore,
            QuantityAfter = fromInventory.Quantity,
            Notes = request.Notes
        };

        _context.InventoryTransactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
