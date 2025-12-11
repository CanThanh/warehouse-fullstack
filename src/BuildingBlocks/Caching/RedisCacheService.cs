using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace BuildingBlocks.Caching;

/// <summary>
/// Redis cache service wrapper
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
    Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
}

public class RedisCacheService : ICacheService
{
    private readonly IDistributedCache _cache;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public RedisCacheService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        var cached = await _cache.GetStringAsync(key, cancellationToken);
        
        if (string.IsNullOrEmpty(cached))
            return default;

        return JsonSerializer.Deserialize<T>(cached, JsonOptions);
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        var serialized = JsonSerializer.Serialize(value, JsonOptions);
        
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromHours(1)
        };

        await _cache.SetStringAsync(key, serialized, options, cancellationToken);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(key, cancellationToken);
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        // Note: This requires Redis-specific implementation
        // For now, we'll just remove the exact key
        await _cache.RemoveAsync(prefix, cancellationToken);
    }
}

/// <summary>
/// Cache key naming conventions
/// </summary>
public static class CacheKeys
{
    public const string MenuTree = "cache:menu-tree";
    public const string UserPermissions = "cache:user:{0}:permissions";
    public const string RolePermissions = "cache:role:{0}:permissions";
    public const string GroupPermissions = "cache:group:{0}:permissions";
    public const string UserMenu = "cache:user:{0}:menu";
    public const string TokenBlacklist = "cache:token:blacklist:{0}";

    public static string UserPermissionsKey(Guid userId) => string.Format(UserPermissions, userId);
    public static string RolePermissionsKey(Guid roleId) => string.Format(RolePermissions, roleId);
    public static string GroupPermissionsKey(Guid groupId) => string.Format(GroupPermissions, groupId);
    public static string UserMenuKey(Guid userId) => string.Format(UserMenu, userId);
    public static string TokenBlacklistKey(string token) => string.Format(TokenBlacklist, token);
}
