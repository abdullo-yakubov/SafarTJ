using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Users.Commands;
using SafarTJ.Application.Users.Queries;
using System.Security.Claims;

namespace SafarTJ.API.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("global")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("users/me")]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var query = new GetProfileQuery(CurrentUserId);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpPatch("users/me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest req, CancellationToken ct)
    {
        var command = new UpdateProfileCommand(
            CurrentUserId,
            req.FirstName,
            req.LastName,
            req.AvatarUrl,
            req.PreferredLanguage,
            req.CountryCode
        );
        await _mediator.Send(command, ct);
        return Ok();
    }

    [HttpGet("users/me/bookings")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> GetMyBookings([FromQuery] BookingFilterQuery q, CancellationToken ct)
    {
        var query = new GetMyBookingsQuery(CurrentUserId, q.Status, q.Page, q.PageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("users/me/favorites")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> GetFavorites(CancellationToken ct)
    {
        var query = new GetFavoritesQuery(CurrentUserId);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpPost("users/me/favorites")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> AddFavorite([FromBody] AddFavoriteRequest req, CancellationToken ct)
    {
        var command = new AddFavoriteCommand(CurrentUserId, req.PropertyId, req.TourId);
        var result = await _mediator.Send(command, ct);
        return StatusCode(201, result);
    }

    [HttpDelete("users/me/favorites/{id:guid}")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> RemoveFavorite(Guid id, CancellationToken ct)
    {
        var command = new RemoveFavoriteCommand(CurrentUserId, id);
        await _mediator.Send(command, ct);
        return Ok();
    }
}
