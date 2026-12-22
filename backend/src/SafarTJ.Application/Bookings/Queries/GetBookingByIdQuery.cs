using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Bookings.Queries;

public record GetBookingByIdQuery(
    Guid BookingId,
    Guid UserId,
    bool IsAdmin
) : IRequest<BookingDto>;

public class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, BookingDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetBookingByIdQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<BookingDto> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var booking = await _db.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        // Authorization checks
        if (!request.IsAdmin)
        {
            if (booking.TouristId != request.UserId)
            {
                var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken);
                if (partner is null)
                {
                    throw new ForbiddenException("You do not have access to this booking.");
                }

                var isPartnerBooking = booking.PropertyId.HasValue &&
                    await _db.Properties.AnyAsync(p => p.Id == booking.PropertyId && p.PartnerId == partner.Id, cancellationToken);

                if (!isPartnerBooking)
                {
                    throw new ForbiddenException("You do not have access to this booking.");
                }
            }
        }

        return _mapper.Map<BookingDto>(booking);
    }
}
