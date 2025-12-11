namespace BuildingBlocks.Abstractions;

/// <summary>
/// Base entity interface with Id
/// </summary>
public interface IEntity
{
    Guid Id { get; set; }
}

/// <summary>
/// Entity with audit fields
/// </summary>
public interface IAuditableEntity : IEntity
{
    DateTime CreatedAt { get; set; }
    string? CreatedBy { get; set; }
    DateTime? UpdatedAt { get; set; }
    string? UpdatedBy { get; set; }
}

/// <summary>
/// Soft delete support
/// </summary>
public interface ISoftDelete
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
    string? DeletedBy { get; set; }
}
