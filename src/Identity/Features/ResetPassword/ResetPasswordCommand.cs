using BuildingBlocks.Common;
using BuildingBlocks.Abstractions;
using BuildingBlocks.Security;
using FluentValidation;
using Identity.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Features.ResetPassword;

/// <summary>
/// Reset password with token
/// </summary>
public record ResetPasswordCommand(string Token, string NewPassword) : IRequest<Result<ResetPasswordResponse>>;

public record ResetPasswordResponse(string Message);

public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Reset token is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");
    }
}

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, Result<ResetPasswordResponse>>
{
    private readonly IdentityDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<ResetPasswordHandler> _logger;

    public ResetPasswordHandler(
        IdentityDbContext context,
        IPasswordHasher passwordHasher,
        ILogger<ResetPasswordHandler> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Result<ResetPasswordResponse>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(
            u => u.PasswordResetToken == request.Token && 
                 u.PasswordResetTokenExpiry > DateTime.UtcNow,
            cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Invalid or expired password reset token used");
            return Result.Failure<ResetPasswordResponse>("Invalid or expired reset token.");
        }

        // Update password
        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Password successfully reset for user {UserId}", user.Id);

        return Result<ResetPasswordResponse>.Success(new ResetPasswordResponse(
            "Password has been reset successfully. You can now login with your new password."));
    }
}
