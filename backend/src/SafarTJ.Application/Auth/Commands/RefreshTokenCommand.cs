using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record RefreshTokenCommand(
    string RawRefreshToken,
    string? RemoteIpAddress
) : IRequest<(string accessToken, string newRefreshToken, int refreshDays)>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, (string accessToken, string newRefreshToken, int refreshDays)>
{
    private readonly IApplicationDbContext _db;
    private readonly ITokenService _tokens;
    private readonly IConfiguration _config;

    public RefreshTokenCommandHandler(
        IApplicationDbContext db,
        ITokenService tokens,
        IConfiguration config)
    {
        _db = db;
        _tokens = tokens;
        _config = config;
    }

    public async Task<(string accessToken, string newRefreshToken, int refreshDays)> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var hash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(request.RawRefreshToken)));

        var stored = await _db.RefreshTokens
            .Include(t => t.User).ThenInclude(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

        if (stored is null)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        // Token Reuse Detection
        if (stored.IsRevoked)
        {
            // Attack suspected! Revoke all tokens for this user.
            var allActiveTokens = await _db.RefreshTokens
                .Where(t => t.UserId == stored.UserId && !t.RevokedAt.HasValue)
                .ToListAsync(cancellationToken);

            foreach (var token in allActiveTokens)
            {
                token.RevokedAt = DateTimeOffset.UtcNow;
            }

            await _db.SaveChangesAsync(cancellationToken);
            throw new ForbiddenException("Suspicious activity detected. Session terminated.");
        }

        if (stored.IsExpired)
        {
            throw new UnauthorizedAccessException("Expired refresh token.");
        }

        // Rotate Refresh Token
        var roles = stored.User.UserRoles.Select(ur => ur.Role.Code).ToList();
        var accessToken = _tokens.GenerateAccessToken(stored.User, roles);

        var (newToken, newHash) = _tokens.GenerateRefreshToken();
        var refreshDays = _config.GetValue<int>("Jwt:RefreshTokenExpirationDays", 30);

        // Revoke the current token
        stored.RevokedAt = DateTimeOffset.UtcNow;

        // Add the new token
        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = stored.UserId,
            TokenHash = newHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(refreshDays),
            CreatedByIp = request.RemoteIpAddress
        });

        await _db.SaveChangesAsync(cancellationToken);

        return (accessToken, newToken, refreshDays);
    }
}
