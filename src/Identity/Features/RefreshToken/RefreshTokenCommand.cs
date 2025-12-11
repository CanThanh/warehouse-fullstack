using MediatR;
using BuildingBlocks.Common;
using BuildingBlocks.Security;
using Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace Identity.Features.RefreshToken;

/// <summary>
/// Refresh token command
/// </summary>
public record RefreshTokenCommand(
    string RefreshToken,
    string? IpAddress,
    string? UserAgent
) : IRequest<Result<RefreshTokenResponse>>;

public record RefreshTokenResponse(
    string AccessToken,
    string RefreshToken
);

/// <summary>
/// Refresh token command handler
/// </summary>
public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponse>>
{
    private readonly IdentityDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(IdentityDbContext context, IJwtTokenService jwtTokenService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<RefreshTokenResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Find refresh token
        var userToken = await _context.UserTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.RefreshToken == request.RefreshToken, cancellationToken);

        if (userToken == null || userToken.IsRevoked)
        {
            return Result.Failure<RefreshTokenResponse>("Invalid refresh token");
        }

        if (userToken.ExpiresAt < DateTime.UtcNow)
        {
            return Result.Failure<RefreshTokenResponse>("Refresh token has expired");
        }

        var user = userToken.User;

        if (!user.IsActive)
        {
            return Result.Failure<RefreshTokenResponse>("User account is inactive");
        }

        // TODO: Get user roles and permissions from Authorization module
        var roles = new List<string>();
        var permissions = new List<string>();

        // Generate new tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Email, roles, permissions);
        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        // Revoke old refresh token
        userToken.IsRevoked = true;

        // Create new refresh token
        var newUserToken = new Entities.UserToken
        {
            UserId = user.Id,
            RefreshToken = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent
        };

        _context.UserTokens.Add(newUserToken);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new RefreshTokenResponse(accessToken, newRefreshToken);
        return Result.Success(response);
    }
}
