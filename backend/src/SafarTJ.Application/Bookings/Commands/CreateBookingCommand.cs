using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Bookings.Commands;

public record CreateBookingCommand(
    string BookingType,
    Guid? PropertyId,
    Guid? TourDepartureId,
    Guid TouristId,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    int GuestsCount,
    string? GuestComment
) : IRequest<BookingDto>;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, BookingDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public CreateBookingCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var softHoldMinutes = 15;
        var holdExpires = DateTimeOffset.UtcNow.AddMinutes(softHoldMinutes);
        decimal totalPrice = 0;

        if (request.BookingType == BookingType.Property)
        {
            if (!request.PropertyId.HasValue)
            {
                throw new Domain.Exceptions.ValidationException("PropertyId", "PropertyId is required for Property booking type.");
            }

            var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == request.PropertyId, cancellationToken)
                ?? throw new NotFoundException("Property", request.PropertyId.Value);

            if (property.Status != PropertyStatus.Published)
            {
                throw new BusinessRuleException("Property is not available for booking.");
            }

            // Check availability
            var days = (request.CheckOut!.Value.DayNumber - request.CheckIn!.Value.DayNumber);
            if (days < property.MinNights)
            {
                throw new BusinessRuleException($"Minimum stay is {property.MinNights} nights.");
            }

            var dates = Enumerable.Range(0, days).Select(i => request.CheckIn.Value.AddDays(i)).ToList();
            var unavailable = await _db.PropertyAvailabilities
                .Where(a => a.PropertyId == request.PropertyId && dates.Contains(a.Date) && !a.IsAvailable)
                .AnyAsync(cancellationToken);

            if (unavailable)
            {
                throw new ConflictException("Some selected dates are not available.");
            }

            // Check conflicting bookings
            var conflict = await _db.Bookings.AnyAsync(b =>
                b.PropertyId == request.PropertyId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Expired &&
                b.CheckIn < request.CheckOut && b.CheckOut > request.CheckIn, cancellationToken);

            if (conflict)
            {
                throw new ConflictException("The selected dates are already booked.");
            }

            totalPrice = property.PricePerNight * days;
        }
        else if (request.BookingType == BookingType.Tour)
        {
            if (!request.TourDepartureId.HasValue)
            {
                throw new Domain.Exceptions.ValidationException("TourDepartureId", "TourDepartureId is required for Tour booking type.");
            }

            var departure = await _db.TourDepartures.Include(d => d.Tour)
                .FirstOrDefaultAsync(d => d.Id == request.TourDepartureId, cancellationToken)
                ?? throw new NotFoundException("TourDeparture", request.TourDepartureId.Value);

            if (departure.SeatsBooked + request.GuestsCount > departure.SeatsTotal)
            {
                throw new ConflictException("Not enough seats available.");
            }

            totalPrice = departure.Tour.PricePerPerson * request.GuestsCount;
            departure.SeatsBooked += (short)request.GuestsCount;
        }

        var booking = new Booking
        {
            BookingType = request.BookingType,
            PropertyId = request.PropertyId,
            TourDepartureId = request.TourDepartureId,
            TouristId = request.TouristId,
            CheckIn = request.CheckIn,
            CheckOut = request.CheckOut,
            GuestsCount = (short)request.GuestsCount,
            TotalPrice = totalPrice,
            Status = BookingStatus.Pending,
            HoldExpiresAt = holdExpires,
            GuestComment = request.GuestComment
        };
        _db.Bookings.Add(booking);

        _db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            Status = BookingStatus.Pending,
            ChangedBy = request.TouristId
        });

        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<BookingDto>(booking);
    }
}
