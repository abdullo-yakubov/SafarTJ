using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record VerifyPhoneCommand(
    Guid UserId,
    string Code
) : IRequest;

public class VerifyPhoneCommandHandler : IRequestHandler<VerifyPhoneCommand>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;

    public VerifyPhoneCommandHandler(IApplicationDbContext db, ICacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task Handle(VerifyPhoneCommand request, CancellationToken cancellationToken)
    {
        var cachedOtp = await _cache.GetAsync<string>($"otp:{request.UserId}", cancellationToken);

        if (cachedOtp != request.Code)
            throw new Domain.Exceptions.ValidationException("code", "Invalid or expired OTP code.");

        var user = await _db.Users.FindAsync([request.UserId], cancellationToken);
        if (user is not null)
        {
            user.PhoneConfirmed = true;
        }

        var profile = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken);
        if (profile is not null)
        {
            profile.VerificationStatus = PartnerVerificationStatus.Verified;
        }

        await _cache.RemoveAsync($"otp:{request.UserId}", cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
