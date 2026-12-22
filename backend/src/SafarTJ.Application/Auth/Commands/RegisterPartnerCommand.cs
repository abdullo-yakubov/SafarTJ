using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Auth.Commands;

public record RegisterPartnerCommand(
    string Email,
    string Password,
    string? Phone,
    string BusinessName,
    string PartnerType
) : IRequest<RegisterResponse>;

public class RegisterPartnerCommandHandler : IRequestHandler<RegisterPartnerCommand, RegisterResponse>
{
    private readonly IApplicationDbContext _db;
    private readonly ICacheService _cache;
    private readonly ISmsService _sms;

    public RegisterPartnerCommandHandler(IApplicationDbContext db, ICacheService cache, ISmsService sms)
    {
        _db = db;
        _cache = cache;
        _sms = sms;
    }

    public async Task<RegisterResponse> Handle(RegisterPartnerCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLower();

        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken))
            throw new ConflictException("Email is already taken.");

        var user = new User
        {
            Email = normalizedEmail,
            Phone = request.Phone,
            FirstName = string.Empty,
            Status = UserStatus.PendingVerification
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        _db.Users.Add(user);

        var partnerRole = await _db.Roles.FirstAsync(r => r.Code == Roles.Partner, cancellationToken);
        _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = partnerRole.Id });

        var profile = new PartnerProfile
        {
            UserId = user.Id,
            BusinessName = request.BusinessName,
            PartnerType = request.PartnerType,
            VerificationStatus = PartnerVerificationStatus.Pending
        };
        _db.PartnerProfiles.Add(profile);

        await _db.SaveChangesAsync(cancellationToken);

        // Send OTP if phone provided
        if (!string.IsNullOrEmpty(request.Phone))
        {
            var otp = Random.Shared.Next(100000, 999999).ToString();
            await _cache.SetAsync($"otp:{user.Id}", otp, TimeSpan.FromMinutes(5), cancellationToken);
            await _sms.SendOtpAsync(request.Phone, otp, cancellationToken);
        }

        return new RegisterResponse(user.Id);
    }
}
