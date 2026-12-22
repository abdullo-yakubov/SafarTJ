using FluentValidation;
using SafarTJ.Application.DTOs;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Validators;

public class CreatePropertyValidator : AbstractValidator<CreatePropertyRequest>
{
    public CreatePropertyValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(t => new[] { PropertyType.GuestHouse, PropertyType.Hostel, PropertyType.Yurt, PropertyType.Hotel }.Contains(t))
            .WithMessage("Invalid property type.");
        RuleFor(x => x.Title).NotNull();
        RuleFor(x => x.Description).NotNull();
        RuleFor(x => x.PricePerNight).GreaterThan(0);
        RuleFor(x => x.Capacity).GreaterThan((short)0);
        RuleFor(x => x.MinNights).GreaterThan((short)0);
        RuleFor(x => x.CancellationPolicy)
            .Must(p => new[] { CancellationPolicyType.Flexible, CancellationPolicyType.Moderate, CancellationPolicyType.Strict }.Contains(p))
            .WithMessage("Invalid cancellation policy.");
        RuleFor(x => x.Lat).InclusiveBetween(-90, 90);
        RuleFor(x => x.Lng).InclusiveBetween(-180, 180);
    }
}

public class CreateBookingValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.BookingType)
            .Must(t => new[] { "Property", "Tour" }.Contains(t))
            .WithMessage("Invalid booking type.");
        RuleFor(x => x.GuestsCount).GreaterThan((short)0);
        RuleFor(x => x.GuestComment).MaximumLength(500);

        When(x => x.BookingType == "Property", () =>
        {
            RuleFor(x => x.PropertyId).NotEmpty().WithMessage("PropertyId is required for Property bookings.");
            RuleFor(x => x.CheckIn).NotEmpty().WithMessage("CheckIn is required for Property bookings.");
            RuleFor(x => x.CheckOut).NotEmpty().WithMessage("CheckOut is required for Property bookings.");
            RuleFor(x => x.CheckOut)
                .GreaterThan(x => x.CheckIn)
                .WithMessage("CheckOut must be after CheckIn.");
        });

        When(x => x.BookingType == "Tour", () =>
        {
            RuleFor(x => x.TourDepartureId).NotEmpty().WithMessage("TourDepartureId is required for Tour bookings.");
        });
    }
}
