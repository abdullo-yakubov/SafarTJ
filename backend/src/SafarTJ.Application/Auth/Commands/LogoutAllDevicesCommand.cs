using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Application.Auth.Commands;

public record LogoutAllDevicesCommand(
    Guid UserId
) : IRequest;

public class LogoutAllDevicesCommandHandler : IRequestHandler<LogoutAllDevicesCommand>
{
    private readonly IApplicationDbContext _db;

    public LogoutAllDevicesCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task Handle(LogoutAllDevicesCommand request, CancellationToken cancellationToken)
    {
        var tokens = await _db.RefreshTokens
            .Where(t => t.UserId == request.UserId && !t.RevokedAt.HasValue)
            .ToListAsync(cancellationToken);

        foreach (var t in tokens)
        {
            t.RevokedAt = DateTimeOffset.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
