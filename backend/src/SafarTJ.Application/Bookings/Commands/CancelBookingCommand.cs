using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Bookings.Commands;

public record CancelBookingCommand(
    Guid BookingId,
    Guid UserId,
    bool IsAdmin,
    string? Reason
) : IRequest;

public class CancelBookingCommandHandler : IRequestHandler<CancelBookingCommand>
{
    private readonly IApplicationDbContext _db;

    public CancelBookingCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        if (booking.TouristId != request.UserId && !request.IsAdmin)
        {
            var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken);
            if (partner is null)
            {
                throw new ForbiddenException("You cannot cancel this booking.");
            }
        }

        if (booking.Status is BookingStatus.Cancelled or BookingStatus.Expired or BookingStatus.Refunded)
        {
            throw new BusinessRuleException("Booking cannot be cancelled in its current state.");
        }

        booking.Status = BookingStatus.Cancelled;
        _db.BookingStatusHistories.Add(new BookingStatusHistory
        {
            BookingId = booking.Id,
            Status = BookingStatus.Cancelled,
            ChangedBy = request.UserId,
            Comment = request.Reason
        });

        await _db.SaveChangesAsync(cancellationToken);
    }
}
