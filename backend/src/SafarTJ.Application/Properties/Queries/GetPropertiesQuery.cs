using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Properties.Queries;

public record GetPropertiesQuery(
    short? Region,
    decimal? PriceMin,
    decimal? PriceMax,
    string? Type,
    string? Sort,
    int Page,
    int PageSize
) : IRequest<PagedResult<PropertyListItemDto>>;

public class GetPropertiesQueryHandler : IRequestHandler<GetPropertiesQuery, PagedResult<PropertyListItemDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public GetPropertiesQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<PropertyListItemDto>> Handle(GetPropertiesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Properties
            .Include(p => p.Photos)
            .Include(p => p.Region)
            .Where(p => p.Status == PropertyStatus.Published)
            .AsNoTracking();

        if (request.Region.HasValue) query = query.Where(p => p.RegionId == request.Region);
        if (request.PriceMin.HasValue) query = query.Where(p => p.PricePerNight >= request.PriceMin);
        if (request.PriceMax.HasValue) query = query.Where(p => p.PricePerNight <= request.PriceMax);
        if (!string.IsNullOrEmpty(request.Type)) query = query.Where(p => p.Type == request.Type);

        var total = await query.CountAsync(cancellationToken);

        query = request.Sort switch
        {
            "price_asc" => query.OrderBy(p => p.PricePerNight),
            "price_desc" => query.OrderByDescending(p => p.PricePerNight),
            "rating" => query.OrderByDescending(p => p.RatingAvg),
            _ => query.OrderByDescending(p => p.ReviewsCount)
        };

        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var mapped = _mapper.Map<List<PropertyListItemDto>>(items);
        return new PagedResult<PropertyListItemDto>(mapped, total, request.Page, request.PageSize);
    }
}
