using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record RegisterUserCommand(
    string Email,
    string Password,
    string FirstName,
    string? LastName,
    string PreferredLanguage
) : IRequest<RegisterResponse>;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterResponse>
{
    private readonly IApplicationDbContext _db;

    public RegisterUserCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<RegisterResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLower();

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken))
            throw new ConflictException("Email is already taken.");

        var user = new User
        {
            Email = normalizedEmail,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PreferredLanguage = request.PreferredLanguage,
            Status = UserStatus.Active,
            EmailConfirmed = false
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        _db.Users.Add(user);

        var touristRole = await _db.Roles.FirstOrDefaultAsync(r => r.Code == Roles.Tourist, cancellationToken);
        if (touristRole != null)
        {
            _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = touristRole.Id });
        }

        await _db.SaveChangesAsync(cancellationToken);

        return new RegisterResponse(user.Id);
    }
}
