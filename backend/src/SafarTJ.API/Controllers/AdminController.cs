using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SafarTJ.Application.Admin.Queries;

namespace SafarTJ.API.Controllers;

/// <summary>
/// Admin endpoints — accessible only by Admin or Moderator roles.
/// All data comes from the shared PostgreSQL database, no separate store.
/// </summary>
[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin,Moderator")]
[EnableRateLimiting("global")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator) => _mediator = mediator;

    // ─── Dashboard ────────────────────────────────────────────────────

    /// <summary>GET /api/v1/admin/stats — returns aggregated dashboard statistics.</summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAdminStatsQuery(), ct);
        return Ok(result);
    }

    // ─── Users ───────────────────────────────────────────────────────

    /// <summary>GET /api/v1/admin/users — paged list with search/role/status filters.</summary>
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetAdminUsersQuery(search, role, status, page, pageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>PATCH /api/v1/admin/users/{id}/status — block, activate, or suspend a user.</summary>
    [HttpPatch("users/{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUserStatus(
        Guid id,
        [FromBody] AdminUpdateUserStatusRequest req,
        CancellationToken ct)
    {
        var command = new AdminUpdateUserStatusCommand(id, req.Status);
        await _mediator.Send(command, ct);
        return NoContent();
    }

    // ─── Bookings ────────────────────────────────────────────────────

    /// <summary>GET /api/v1/admin/bookings — paged list of all bookings.</summary>
    [HttpGet("bookings")]
    public async Task<IActionResult> GetBookings(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetAdminBookingsQuery(status, page, pageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}

public record AdminUpdateUserStatusRequest(string Status);
