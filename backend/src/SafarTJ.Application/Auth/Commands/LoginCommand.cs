using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record LoginCommand(
    string Email,
    string Password,
    string? RemoteIpAddress
) : IRequest<(LoginResponse response, string refreshToken, int refreshDays)>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, (LoginResponse response, string refreshToken, int refreshDays)>
{
    private readonly IApplicationDbContext _db;
    private readonly ITokenService _tokens;
    private readonly ICacheService _cache;
    private readonly IConfiguration _config;

    public LoginCommandHandler(
        IApplicationDbContext db,
        ITokenService tokens,
        ICacheService cache,
        IConfiguration config)
    {
        _db = db;
        _tokens = tokens;
        _cache = cache;
        _config = config;
    }

    public async Task<(LoginResponse response, string refreshToken, int refreshDays)> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLower();
        var lockoutKey = $"lockout:{normalizedEmail}";
        var attemptsKey = $"attempts:{normalizedEmail}";

        // Brute Force Lockout Check
        if (await _cache.GetAsync<bool>(lockoutKey, cancellationToken))
        {
            throw new ForbiddenException("Account temporarily locked due to multiple failed login attempts. Try again in 15 minutes.");
        }

        var user = await _db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (user is null)
        {
            await IncrementFailedAttemptsAsync(attemptsKey, lockoutKey, cancellationToken);
            throw new Domain.Exceptions.ValidationException("email", "Invalid email or password.");
        }

        if (user.Status == UserStatus.Blocked)
        {
            throw new ForbiddenException("Your account has been blocked.");
        }

        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            await IncrementFailedAttemptsAsync(attemptsKey, lockoutKey, cancellationToken);
            throw new Domain.Exceptions.ValidationException("email", "Invalid email or password.");
        }

        // Login success - Reset failed attempts
        await _cache.RemoveAsync(attemptsKey, cancellationToken);
        await _cache.RemoveAsync(lockoutKey, cancellationToken);

        var roles = user.UserRoles.Select(ur => ur.Role.Code).ToList();
        var accessToken = _tokens.GenerateAccessToken(user, roles);
        var (refreshToken, refreshHash) = _tokens.GenerateRefreshToken();

        var refreshDays = _config.GetValue<int>("Jwt:RefreshTokenExpirationDays", 30);
        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(refreshDays),
            CreatedByIp = request.RemoteIpAddress
        });

        await _db.SaveChangesAsync(cancellationToken);

        var userDto = new LoginUserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.AvatarUrl,
            roles
        );
        var response = new LoginResponse(accessToken, DateTimeOffset.UtcNow.AddDays(refreshDays), userDto);
        return (response, refreshToken, refreshDays);
    }

    private async Task IncrementFailedAttemptsAsync(string attemptsKey, string lockoutKey, CancellationToken cancellationToken)
    {
        var attempts = await _cache.GetAsync<int>(attemptsKey, cancellationToken);
        attempts++;

        if (attempts >= 5)
        {
            // Lockout for 15 minutes
            await _cache.SetAsync(lockoutKey, true, TimeSpan.FromMinutes(15), cancellationToken);
            await _cache.RemoveAsync(attemptsKey, cancellationToken);
        }
        else
        {
            await _cache.SetAsync(attemptsKey, attempts, TimeSpan.FromMinutes(15), cancellationToken);
        }
    }
}
