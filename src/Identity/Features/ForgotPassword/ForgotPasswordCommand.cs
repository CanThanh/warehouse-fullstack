using BuildingBlocks.Common;
using BuildingBlocks.Abstractions;
using FluentValidation;
using Identity.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Features.ForgotPassword;

/// <summary>
/// Forgot password request
/// </summary>
public record ForgotPasswordCommand(string Email) : IRequest<Result<ForgotPasswordResponse>>;

public record ForgotPasswordResponse(string Message);

public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");
    }
}

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, Result<ForgotPasswordResponse>>
{
    private readonly IdentityDbContext _context;
    private readonly ILogger<ForgotPasswordHandler> _logger;

    public ForgotPasswordHandler(IdentityDbContext context, ILogger<ForgotPasswordHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<ForgotPasswordResponse>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);
        
        // Always return success to prevent email enumeration attacks
        if (user == null)
        {
            _logger.LogWarning("Password reset requested for non-existent email: {Email}", request.Email);
            return Result<ForgotPasswordResponse>.Success(new ForgotPasswordResponse(
                "If an account with that email exists, a password reset link has been sent."));
        }

        // Generate reset token
        var resetToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        user.PasswordResetToken = resetToken;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);

        await _context.SaveChangesAsync(cancellationToken);

        // TODO: Send actual email in production
        // For now, log the token for development purposes
        _logger.LogInformation(
            "Password reset token generated for {Email}. Token: {Token} (expires at {Expiry})",
            request.Email,
            resetToken,
            user.PasswordResetTokenExpiry);

        return Result<ForgotPasswordResponse>.Success(new ForgotPasswordResponse(
            "If an account with that email exists, a password reset link has been sent."));
    }
}
