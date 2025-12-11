using BuildingBlocks.Abstractions;

namespace Identity.Entities;

/// <summary>
/// User entity
/// </summary>
public class User : SoftDeleteEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public bool EmailConfirmed { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiry { get; set; }

    // Navigation properties (same module only)
    public ICollection<UserToken> Tokens { get; set; } = new List<UserToken>();
    
    // Note: UserRoles and UserGroups are managed in Authorization module
    // Cross-module relationships are queried separately to avoid circular dependencies
}
