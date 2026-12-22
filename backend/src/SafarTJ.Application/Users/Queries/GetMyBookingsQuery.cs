using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Application.Users.Queries;

public record GetMyBookingsQuery(
    Guid UserId,
    string? Status,
    int Page,
    int PageSize
) : IRequest<PagedResult<BookingDto>>;

public class GetMyBookingsQueryHandler : IRequestHandler<GetMyBookingsQuery, PagedResult<BookingDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetMyBookingsQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<BookingDto>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Bookings
            .AsNoTracking()
            .Where(b => b.TouristId == request.UserId);

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(b => b.Status == request.Status);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(b => b.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToListAsync(cancellationToken);

        var mapped = _mapper.Map<List<BookingDto>>(items);
        return new PagedResult<BookingDto>(mapped, total, request.Page, request.PageSize);
    }
}
