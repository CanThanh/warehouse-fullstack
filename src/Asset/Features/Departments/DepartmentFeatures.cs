using MediatR;
using BuildingBlocks.Common;
using Asset.Data;
using Asset.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asset.Features.Departments;

// DTOs
public record DepartmentDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid? ParentId,
    string? ParentName,
    string? Address,
    string? PhoneNumber,
    string? Email,
    string? ManagerName,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record GetDepartmentsResponse(
    List<DepartmentDto> Departments,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages
);

// Get Departments Query
public record GetDepartmentsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null
) : IRequest<Result<GetDepartmentsResponse>>;

public class GetDepartmentsQueryHandler : IRequestHandler<GetDepartmentsQuery, Result<GetDepartmentsResponse>>
{
    private readonly AssetDbContext _context;

    public GetDepartmentsQueryHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetDepartmentsResponse>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Departments
            .Where(d => !d.IsDeleted)
            .Include(d => d.Parent)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(d => d.Name.Contains(request.SearchTerm) || d.Code.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

        var departments = await query
            .OrderBy(d => d.DisplayOrder).ThenBy(d => d.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new DepartmentDto(
                d.Id, d.Code, d.Name, d.Description, d.ParentId,
                d.Parent != null ? d.Parent.Name : null,
                d.Address, d.PhoneNumber, d.Email, d.ManagerName,
                d.DisplayOrder, d.IsActive, d.CreatedAt, d.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return Result.Success(new GetDepartmentsResponse(departments, totalCount, request.PageNumber, request.PageSize, totalPages));
    }
}

// Create Department Command
public record CreateDepartmentCommand(
    string Code,
    string Name,
    string? Description,
    Guid? ParentId,
    string? Address,
    string? PhoneNumber,
    string? Email,
    string? ManagerName,
    int DisplayOrder = 0,
    bool IsActive = true
) : IRequest<Result<DepartmentDto>>;

public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly AssetDbContext _context;

    public CreateDepartmentCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Departments.AnyAsync(d => d.Code == request.Code && !d.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<DepartmentDto>("Department code already exists");

        var department = new Department
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            ParentId = request.ParentId,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            ManagerName = request.ManagerName,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync(cancellationToken);

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await _context.Departments.FindAsync(new object[] { request.ParentId.Value }, cancellationToken);
            parentName = parent?.Name;
        }

        return Result.Success(new DepartmentDto(
            department.Id, department.Code, department.Name, department.Description, department.ParentId, parentName,
            department.Address, department.PhoneNumber, department.Email, department.ManagerName,
            department.DisplayOrder, department.IsActive, department.CreatedAt, department.UpdatedAt
        ));
    }
}

// Update Department Command
public record UpdateDepartmentCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    Guid? ParentId,
    string? Address,
    string? PhoneNumber,
    string? Email,
    string? ManagerName,
    int DisplayOrder,
    bool IsActive
) : IRequest<Result<DepartmentDto>>;

public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result<DepartmentDto>>
{
    private readonly AssetDbContext _context;

    public UpdateDepartmentCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _context.Departments.FindAsync(new object[] { request.Id }, cancellationToken);
        if (department == null || department.IsDeleted)
            return Result.Failure<DepartmentDto>("Department not found");

        var exists = await _context.Departments.AnyAsync(d => d.Code == request.Code && d.Id != request.Id && !d.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<DepartmentDto>("Department code already exists");

        department.Code = request.Code;
        department.Name = request.Name;
        department.Description = request.Description;
        department.ParentId = request.ParentId;
        department.Address = request.Address;
        department.PhoneNumber = request.PhoneNumber;
        department.Email = request.Email;
        department.ManagerName = request.ManagerName;
        department.DisplayOrder = request.DisplayOrder;
        department.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await _context.Departments.FindAsync(new object[] { request.ParentId.Value }, cancellationToken);
            parentName = parent?.Name;
        }

        return Result.Success(new DepartmentDto(
            department.Id, department.Code, department.Name, department.Description, department.ParentId, parentName,
            department.Address, department.PhoneNumber, department.Email, department.ManagerName,
            department.DisplayOrder, department.IsActive, department.CreatedAt, department.UpdatedAt
        ));
    }
}

// Delete Department Command
public record DeleteDepartmentCommand(Guid Id) : IRequest<Result<bool>>;

public class DeleteDepartmentCommandHandler : IRequestHandler<DeleteDepartmentCommand, Result<bool>>
{
    private readonly AssetDbContext _context;

    public DeleteDepartmentCommandHandler(AssetDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _context.Departments.FindAsync(new object[] { request.Id }, cancellationToken);
        if (department == null || department.IsDeleted)
            return Result.Failure<bool>("Department not found");

        var hasAssets = await _context.Assets.AnyAsync(a => a.DepartmentId == request.Id && !a.IsDeleted, cancellationToken);
        if (hasAssets)
            return Result.Failure<bool>("Cannot delete department with existing assets");

        department.IsDeleted = true;
        department.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
