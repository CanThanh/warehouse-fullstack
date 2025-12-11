using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace BuildingBlocks.Middleware;

/// <summary>
/// Middleware to validate JWT token and extract user information
/// </summary>
public class JwtAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtAuthenticationMiddleware> _logger;

    public JwtAuthenticationMiddleware(RequestDelegate next, ILogger<JwtAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // JWT authentication is already handled by UseAuthentication() middleware
        // This middleware just logs authentication info and can add custom logic

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
            var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            _logger.LogInformation(
                "Authenticated request: UserId={UserId}, Email={Email}, Roles={Roles}",
                userId, email, string.Join(", ", roles));

            // Add user info to HttpContext.Items for easy access in handlers
            context.Items["UserId"] = userId;
            context.Items["UserEmail"] = email;
            context.Items["UserRoles"] = roles;
        }

        await _next(context);
    }
}
