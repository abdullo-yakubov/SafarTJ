using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Properties.Queries;

public record SearchPropertiesQuery(
    string? Q,
    double? Lat,
    double? Lng,
    double? RadiusKm,
    int Page,
    int PageSize
) : IRequest<PagedResult<PropertyListItemDto>>;

public class SearchPropertiesQueryHandler : IRequestHandler<SearchPropertiesQuery, PagedResult<PropertyListItemDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public SearchPropertiesQueryHandler(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<PagedResult<PropertyListItemDto>> Handle(SearchPropertiesQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Properties
            .Include(p => p.Photos)
            .Include(p => p.Region)
            .Where(p => p.Status == PropertyStatus.Published)
            .AsNoTracking();

        if (!string.IsNullOrEmpty(request.Q))
        {
            var lower = request.Q.ToLower();
            query = query.Where(p =>
                EF.Functions.Like(EF.Property<string>(p, "title"), $"%{lower}%") ||
                EF.Functions.Like(EF.Property<string>(p, "description"), $"%{lower}%") ||
                p.AddressText != null && p.AddressText.ToLower().Contains(lower));
        }

        if (request.Lat.HasValue && request.Lng.HasValue && request.RadiusKm.HasValue)
        {
            var center = new Point(request.Lng.Value, request.Lat.Value) { SRID = 4326 };
            var radiusMeters = request.RadiusKm.Value * 1000;
            query = query.Where(p => p.Geom.IsWithinDistance(center, radiusMeters));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var mapped = _mapper.Map<List<PropertyListItemDto>>(items);
        return new PagedResult<PropertyListItemDto>(mapped, total, request.Page, request.PageSize);
    }
}
