using MediatR;
using BuildingBlocks.Common;
using BuildingBlocks.Security;
using BuildingBlocks.Caching;
using Identity.Data;
using Identity.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Features.Login;

/// <summary>
/// Login command
/// </summary>
public record LoginCommand(
    string Email,
    string Password,
    string? IpAddress,
    string? UserAgent
) : IRequest<Result<LoginResponse>>;

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    Guid UserId,
    string Email,
    string FirstName,
    string LastName
);

/// <summary>
/// Login command handler
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IdentityDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ICacheService _cacheService;

    public LoginCommandHandler(
        IdentityDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        ICacheService cacheService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _cacheService = cacheService;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Find user by email
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user == null || !_passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
        {
            return Result.Failure<LoginResponse>("Invalid email or password");
        }

        if (!user.IsActive)
        {
            return Result.Failure<LoginResponse>("User account is inactive");
        }

        // TODO: Get user roles and permissions from Authorization module
        // Note: Cannot directly reference AuthorizationDbContext due to circular dependency
        // Solution: Create a separate service in Authorization module to get roles
        var roles = new List<string>();
        var permissions = new List<string>();

        // Generate tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Email, roles, permissions);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        // Save refresh token
        var userToken = new UserToken
        {
            UserId = user.Id,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent
        };

        _context.UserTokens.Add(userToken);

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync(cancellationToken);

        var response = new LoginResponse(
            accessToken,
            refreshToken,
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName
        );

        return Result.Success(response);
    }
}
