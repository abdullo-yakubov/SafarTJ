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
[Route("api/v1/tours")]
public class ToursController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public ToursController(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var query = _db.Tours.Where(t => t.Status == TourStatus.Published);
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(t => t.RatingAvg)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return Ok(new PagedResult<TourListItemDto>(_mapper.Map<List<TourListItemDto>>(items), total, page, pageSize));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var tour = await _db.Tours
            .Include(t => t.Departures)
            .Include(t => t.ItineraryDays)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tour", id);
        return Ok(_mapper.Map<TourDetailDto>(tour));
    }

    [HttpPost]
    [Authorize(Roles = "Partner")]
    public async Task<IActionResult> Create([FromBody] CreateTourRequest req, CancellationToken ct)
    {
        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == CurrentUserId, ct)
            ?? throw new NotFoundException("PartnerProfile", CurrentUserId);

        var tour = new Tour
        {
            PartnerId = partner.Id,
            Title = req.Title.ToDictionary(),
            Description = req.Description.ToDictionary(),
            RouteId = req.RouteId,
            DurationDays = req.DurationDays,
            PricePerPerson = req.PricePerPerson,
            MinGroupSize = req.MinGroupSize,
            MaxGroupSize = req.MaxGroupSize,
            Includes = req.Includes,
            Excludes = req.Excludes,
            Status = TourStatus.Draft
        };
        _db.Tours.Add(tour);
        await _db.SaveChangesAsync(ct);
        return StatusCode(201, new { tour.Id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Partner,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTourRequest req, CancellationToken ct)
    {
        var tour = await _db.Tours.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tour", id);

        await EnsureOwner(tour.PartnerId, ct);

        if (req.Title != null) tour.Title = req.Title.ToDictionary();
        if (req.Description != null) tour.Description = req.Description.ToDictionary();
        if (req.RouteId.HasValue) tour.RouteId = req.RouteId;
        if (req.DurationDays.HasValue) tour.DurationDays = req.DurationDays.Value;
        if (req.PricePerPerson.HasValue) tour.PricePerPerson = req.PricePerPerson.Value;
        if (req.MinGroupSize.HasValue) tour.MinGroupSize = req.MinGroupSize.Value;
        if (req.MaxGroupSize.HasValue) tour.MaxGroupSize = req.MaxGroupSize.Value;
        if (req.Includes != null) tour.Includes = req.Includes;
        if (req.Excludes != null) tour.Excludes = req.Excludes;

        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPost("{id:guid}/departures")]
    [Authorize(Roles = "Partner")]
    public async Task<IActionResult> AddDeparture(Guid id, [FromBody] AddDepartureRequest req, CancellationToken ct)
    {
        var tour = await _db.Tours.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tour", id);

        await EnsureOwner(tour.PartnerId, ct);

        var dep = new TourDeparture { TourId = tour.Id, StartDate = req.StartDate, SeatsTotal = req.SeatsTotal };
        _db.TourDepartures.Add(dep);
        await _db.SaveChangesAsync(ct);
        return StatusCode(201, _mapper.Map<TourDepartureDto>(dep));
    }

    [HttpPost("{id:guid}/submit-for-review")]
    [Authorize(Roles = "Partner")]
    public async Task<IActionResult> SubmitForReview(Guid id, CancellationToken ct)
    {
        var tour = await _db.Tours.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tour", id);

        await EnsureOwner(tour.PartnerId, ct);

        if (tour.Status != TourStatus.Draft) throw new BusinessRuleException("Only Draft tours can be submitted for review.");
        tour.Status = TourStatus.PendingReview;
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    private async Task EnsureOwner(Guid partnerId, CancellationToken ct)
    {
        if (User.IsInRole("Admin")) return;
        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == CurrentUserId, ct);
        if (partner?.Id != partnerId) throw new ForbiddenException();
    }
}
