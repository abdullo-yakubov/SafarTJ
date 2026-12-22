using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Exceptions;

namespace SafarTJ.Application.Bookings.Queries;

public record GetPartnerBookingsQuery(
    Guid UserId,
    int Page,
    int PageSize
) : IRequest<PagedResult<BookingDto>>;

public class GetPartnerBookingsQueryHandler : IRequestHandler<GetPartnerBookingsQuery, PagedResult<BookingDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetPartnerBookingsQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<BookingDto>> Handle(GetPartnerBookingsQuery request, CancellationToken cancellationToken)
    {
        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == request.UserId, cancellationToken)
            ?? throw new NotFoundException("PartnerProfile", request.UserId);

        var propertyIds = await _db.Properties
            .AsNoTracking()
            .Where(p => p.PartnerId == partner.Id)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        var query = _db.Bookings
            .AsNoTracking()
            .Where(b => b.PropertyId.HasValue && propertyIds.Contains(b.PropertyId.Value));

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(b => b.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var mapped = _mapper.Map<List<BookingDto>>(items);
        return new PagedResult<BookingDto>(mapped, total, request.Page, request.PageSize);
    }
}
