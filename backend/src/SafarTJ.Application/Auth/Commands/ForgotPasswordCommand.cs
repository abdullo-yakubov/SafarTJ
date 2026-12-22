using System.Security.Cryptography;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Application.Auth.Commands;

public record ForgotPasswordCommand(
    string Email
) : IRequest;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly IEmailService _email;

    public ForgotPasswordCommandHandler(IApplicationDbContext db, ICacheService cache, IEmailService email)
    {
        _db = db;
        _cache = cache;
        _email = email;
    }

    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);
        if (user is not null)
        {
            var resetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            await _cache.SetAsync($"reset:{resetToken}", user.Id.ToString(), TimeSpan.FromHours(1), cancellationToken);
            await _email.SendPasswordResetAsync(user.Email, resetToken, cancellationToken);
        }
    }
}
