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
[Route("api/v1")]
public class GbaoController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _storage;

    public GbaoController(IApplicationDbContext db, IMapper mapper, IFileStorageService storage)
    {
        _db = db;
        _mapper = mapper;
        _storage = storage;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("gbao-applications")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> Create([FromForm] CreateGbaoApplicationRequest req, IFormFile passportScan, CancellationToken ct)
    {
        if (passportScan is null || passportScan.Length == 0)
            throw new Domain.Exceptions.ValidationException("passportScan", "Passport scan is required.");

        await using var stream = passportScan.OpenReadStream();
        var scanUrl = await _storage.UploadAsync(stream, passportScan.FileName, passportScan.ContentType, "gbao-scans", ct);

        // NOTE: passport_number is stored here as-is. In production: encrypt with AES-256 before storage.
        var app = new GbaoPermitApplication
        {
            TouristId = CurrentUserId,
            FullName = req.FullName,
            PassportNumber = req.PassportNumber,
            Nationality = req.Nationality,
            TripStartDate = req.TripStartDate,
            TripEndDate = req.TripEndDate,
            RouteDescription = req.RouteDescription,
            PassportScanUrl = scanUrl,
            Status = GbaoStatus.Submitted
        };
        _db.GbaoPermitApplications.Add(app);
        await _db.SaveChangesAsync(ct);

        return StatusCode(201, _mapper.Map<GbaoApplicationDto>(app));
    }

    [HttpGet("gbao-applications/me")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> GetMyApplications(CancellationToken ct)
    {
        var apps = await _db.GbaoPermitApplications
            .Where(a => a.TouristId == CurrentUserId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

        return Ok(_mapper.Map<List<GbaoApplicationDto>>(apps));
    }

    [HttpGet("admin/gbao-applications")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var query = _db.GbaoPermitApplications.AsQueryable();
        if (!string.IsNullOrEmpty(status)) query = query.Where(a => a.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return Ok(new PagedResult<GbaoApplicationDto>(_mapper.Map<List<GbaoApplicationDto>>(items), total, page, pageSize));
    }

    [HttpPatch("admin/gbao-applications/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Moderate(Guid id, [FromBody] ModerateGbaoRequest req, CancellationToken ct)
    {
        var app = await _db.GbaoPermitApplications.FindAsync([id], ct)
            ?? throw new NotFoundException("GbaoPermitApplication", id);

        app.Status = req.Status;
        app.OperatorComment = req.OperatorComment;
        await _db.SaveChangesAsync(ct);
        return Ok(_mapper.Map<GbaoApplicationDto>(app));
    }
}
