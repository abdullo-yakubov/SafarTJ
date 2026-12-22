using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;
using System.Security.Claims;

namespace SafarTJ.API.Controllers;

[ApiController]
[Route("api/v1/routes")]
public class RoutesController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public RoutesController(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private Guid CurrentUserId => User.Identity?.IsAuthenticated == true
        ? Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        : Guid.Empty;

    [HttpGet]
    public async Task<IActionResult> GetList(CancellationToken ct)
    {
        var routes = await _db.Routes.ToListAsync(ct);
        return Ok(_mapper.Map<List<RouteListItemDto>>(routes));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var route = await _db.Routes
            .Include(r => r.RoutePoints).ThenInclude(p => p.Location)
            .Include(r => r.StatusUpdates)
            .FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new NotFoundException("Route", id);

        return Ok(_mapper.Map<RouteDetailDto>(route));
    }

    [HttpGet("{id:guid}/offline-package")]
    public async Task<IActionResult> GetOfflinePackage(Guid id, CancellationToken ct)
    {
        var route = await _db.Routes.Include(r => r.RoutePoints).ThenInclude(p => p.Location)
            .FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new NotFoundException("Route", id);

        var locations = route.RoutePoints
            .Where(p => p.Location != null)
            .Select(p => _mapper.Map<LocationDto>(p.Location!))
            .ToList();

        // MOCK IMPLEMENTATION — in production, generate/return real vector tile package URL
        var packageUrl = $"https://s3.safartj.com/offline-packages/route-{id}.mbtiles";

        return Ok(new OfflinePackageDto(packageUrl, locations));
    }

    [HttpPost("{id:guid}/status-updates")]
    [Authorize(Roles = "Partner,Moderator")]
    public async Task<IActionResult> AddStatusUpdate(Guid id, [FromBody] AddRouteStatusRequest req, CancellationToken ct)
    {
        if (!await _db.Routes.AnyAsync(r => r.Id == id, ct))
            throw new NotFoundException("Route", id);

        var update = new RouteStatusUpdate
        {
            RouteId = id,
            ReportedBy = CurrentUserId,
            Status = req.Status,
            Comment = req.Comment
        };
        _db.RouteStatusUpdates.Add(update);
        await _db.SaveChangesAsync(ct);
        return StatusCode(201, _mapper.Map<RouteStatusUpdateDto>(update));
    }
}

[ApiController]
[Route("api/v1/locations")]
public class LocationsController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public LocationsController(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetLocations([FromQuery] string? type, [FromQuery] string? bbox, CancellationToken ct)
    {
        var query = _db.Locations.AsQueryable();

        if (!string.IsNullOrEmpty(type)) query = query.Where(l => l.Type == type);

        if (!string.IsNullOrEmpty(bbox))
        {
            var parts = bbox.Split(',');
            if (parts.Length == 4 &&
                double.TryParse(parts[0], out var minLng) && double.TryParse(parts[1], out var minLat) &&
                double.TryParse(parts[2], out var maxLng) && double.TryParse(parts[3], out var maxLat))
            {
                query = query.Where(l =>
                    l.Geom.X >= minLng && l.Geom.X <= maxLng &&
                    l.Geom.Y >= minLat && l.Geom.Y <= maxLat);
            }
        }

        var items = await query.Take(500).ToListAsync(ct);
        return Ok(_mapper.Map<List<LocationDto>>(items));
    }
}
