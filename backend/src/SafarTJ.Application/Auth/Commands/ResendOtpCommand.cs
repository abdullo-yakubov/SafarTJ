using MediatR;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record ResendOtpCommand(
    Guid UserId
) : IRequest;

public class ResendOtpCommandHandler : IRequestHandler<ResendOtpCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly ISmsService _sms;

    public ResendOtpCommandHandler(IApplicationDbContext db, ICacheService cache, ISmsService sms)
    {
        _db = db;
        _cache = cache;
        _sms = sms;
    }

    public async Task Handle(ResendOtpCommand request, CancellationToken cancellationToken)
    {
        var rateLimitKey = $"otp_rate:{request.UserId}";
        var count = await _cache.GetCounterAsync(rateLimitKey, cancellationToken);
        if (count >= 5)
        {
            throw new BusinessRuleException("Too many OTP requests. Try again later.");
        }

        var user = await _db.Users.FindAsync([request.UserId], cancellationToken);
        if (user?.Phone is null)
        {
            throw new NotFoundException("User Phone", request.UserId);
        }

        var otp = Random.Shared.Next(100000, 999999).ToString();
        await _cache.SetAsync($"otp:{request.UserId}", otp, TimeSpan.FromMinutes(5), cancellationToken);
        await _cache.IncrementAsync(rateLimitKey, TimeSpan.FromHours(1), cancellationToken);
        await _sms.SendOtpAsync(user.Phone, otp, cancellationToken);
    }
}
