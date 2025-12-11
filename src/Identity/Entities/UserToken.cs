using BuildingBlocks.Abstractions;

namespace Identity.Entities;

/// <summary>
/// User refresh token entity
/// </summary>
public class UserToken : Entity
{
    public Guid UserId { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    // Navigation property
    public User User { get; set; } = null!;
}
