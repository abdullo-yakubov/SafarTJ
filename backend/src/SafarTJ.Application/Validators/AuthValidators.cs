using FluentValidation;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Common.Extensions;

namespace SafarTJ.Application.Validators;

public class RegisterTouristValidator : AbstractValidator<RegisterTouristRequest>
{
    public RegisterTouristValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256).MustNotContainDangerousInput();
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).MustNotContainDangerousInput();
        RuleFor(x => x.LastName).MaximumLength(100).MustNotContainDangerousInput();
        RuleFor(x => x.PreferredLanguage).Must(l => new[] { "en", "ru", "tj" }.Contains(l))
            .WithMessage("Supported languages: en, ru, tj.");
    }
}

public class RegisterPartnerValidator : AbstractValidator<RegisterPartnerRequest>
{
    public RegisterPartnerValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256).MustNotContainDangerousInput();
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.BusinessName).NotEmpty().MaximumLength(200).MustNotContainDangerousInput();
        RuleFor(x => x.PartnerType)
            .NotEmpty()
            .Must(t => new[] { "GuestHouse", "Guide", "Driver", "YurtCamp" }.Contains(t))
            .WithMessage("Invalid partner type. Allowed: GuestHouse, Guide, Driver, YurtCamp.");
        RuleFor(x => x.Phone).MaximumLength(20).MustNotContainDangerousInput();
    }
}

public class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class ResetPasswordValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
    }
}
