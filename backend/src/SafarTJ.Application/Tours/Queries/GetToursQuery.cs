using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Tours.Queries;

public record GetToursQuery(
    int Page,
    int PageSize
) : IRequest<PagedResult<TourListItemDto>>;

public class GetToursQueryHandler : IRequestHandler<GetToursQuery, PagedResult<TourListItemDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetToursQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<TourListItemDto>> Handle(GetToursQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Tours
            .Where(t => t.Status == TourStatus.Published)
            .AsNoTracking();

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.RatingAvg)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var mapped = _mapper.Map<List<TourListItemDto>>(items);
        return new PagedResult<TourListItemDto>(mapped, total, request.Page, request.PageSize);
    }
}
