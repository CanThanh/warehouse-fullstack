namespace BuildingBlocks.Abstractions;

/// <summary>
/// Base entity class
/// </summary>
public abstract class Entity : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

/// <summary>
/// Auditable entity with tracking fields
/// </summary>
public abstract class AuditableEntity : Entity, IAuditableEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// Entity with soft delete support
/// </summary>
public abstract class SoftDeleteEntity : AuditableEntity, ISoftDelete
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }
}
