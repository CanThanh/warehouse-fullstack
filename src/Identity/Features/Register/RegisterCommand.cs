using MediatR;
using BuildingBlocks.Common;
using BuildingBlocks.Security;
using BuildingBlocks.Exceptions;
using Identity.Data;
using Identity.Entities;
using Microsoft.EntityFrameworkCore;

namespace Identity.Features.Register;

/// <summary>
/// Register command
/// </summary>
public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber
) : IRequest<Result<RegisterResponse>>;

public record RegisterResponse(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName
);

/// <summary>
/// Register command handler
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResponse>>
{
    private readonly IdentityDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(IdentityDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<RegisterResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // Check if email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (existingUser != null)
        {
            return Result.Failure<RegisterResponse>("Email already exists");
        }

        // Create new user
        var user = new User
        {
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            IsActive = true,
            EmailConfirmed = false
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new RegisterResponse(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName
        );

        return Result.Success(response);
    }
}
