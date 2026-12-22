using MediatR;
using Microsoft.AspNetCore.Identity;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record ResetPasswordCommand(
    string Token,
    string NewPassword
) : IRequest;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;

    public ResetPasswordCommandHandler(IApplicationDbContext db, ICacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var userIdStr = await _cache.GetAsync<string>($"reset:{request.Token}", cancellationToken);
        if (userIdStr is null)
        {
            throw new Domain.Exceptions.ValidationException("token", "Invalid or expired reset token.");
        }

        var userId = Guid.Parse(userIdStr);
        var user = await _db.Users.FindAsync([userId], cancellationToken)
            ?? throw new NotFoundException("User", userId);

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _cache.RemoveAsync($"reset:{request.Token}", cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
