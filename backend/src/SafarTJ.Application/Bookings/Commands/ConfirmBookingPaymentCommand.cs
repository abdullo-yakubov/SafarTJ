using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Bookings.Commands;

public record ConfirmBookingPaymentCommand(
    Guid BookingId,
    Guid UserId
) : IRequest<BookingDto>;

public class ConfirmBookingPaymentCommandHandler : IRequestHandler<ConfirmBookingPaymentCommand, BookingDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public ConfirmBookingPaymentCommandHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<BookingDto> Handle(ConfirmBookingPaymentCommand request, CancellationToken cancellationToken)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == request.BookingId && b.TouristId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        if (booking.Status != BookingStatus.AwaitingPayment)
        {
            throw new BusinessRuleException("Booking is not awaiting payment.");
        }

        booking.Status = BookingStatus.Confirmed;
        _db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            Status = BookingStatus.Confirmed,
            ChangedBy = request.UserId
        });

        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<BookingDto>(booking);
    }
}
