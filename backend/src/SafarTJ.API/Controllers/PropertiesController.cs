using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Properties.Commands;
using SafarTJ.Application.Properties.Queries;
using System.Security.Claims;

namespace SafarTJ.API.Controllers;

[ApiController]
[Route("api/v1/properties")]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("global")]
public class PropertiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PropertiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PropertySearchQuery q, CancellationToken ct)
    {
        var query = new GetPropertiesQuery(q.Region, q.PriceMin, q.PriceMax, q.Type, q.Sort, q.Page, q.PageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] PropertySearchQuery q, CancellationToken ct)
    {
        var query = new SearchPropertiesQuery(q.Q, q.Lat, q.Lng, q.RadiusKm, q.Page, q.PageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var query = new GetPropertyDetailQuery(id);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Partner")]
    public async Task<IActionResult> Create([FromBody] CreatePropertyRequest req, CancellationToken ct)
    {
        var command = new CreatePropertyCommand(
            CurrentUserId,
            req.Type,
            req.Title,
            req.Description,
            req.RegionId,
            req.Lat,
            req.Lng,
            req.AddressText,
            req.PricePerNight,
            req.Currency,
            req.Capacity,
            req.MinNights,
            req.CancellationPolicy,
            req.AmenityIds
        );
        var result = await _mediator.Send(command, ct);
        return StatusCode(201, new { Id = result });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Partner,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePropertyRequest req, CancellationToken ct)
    {
        var command = new UpdatePropertyCommand(
            CurrentUserId,
            id,
            req.Type,
            req.Title,
            req.Description,
            req.RegionId,
            req.Lat,
            req.Lng,
            req.AddressText,
            req.PricePerNight,
            req.Currency,
            req.Capacity,
            req.MinNights,
            req.CancellationPolicy
        );
        await _mediator.Send(command, ct);
        return Ok();
    }

    [HttpPost("{id:guid}/photos")]
    [Authorize(Roles = "Partner")]
    public async Task<IActionResult> UploadPhotos(Guid id, IFormFileCollection files, CancellationToken ct)
    {
        var command = new UploadPropertyPhotosCommand(CurrentUserId, id, files);
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}/photos/{photoId:guid}")]
    [Authorize(Roles = "Partner,Admin")]
    public async Task<IActionResult> DeletePhoto(Guid id, Guid photoId, CancellationToken ct)
    {
        var command = new DeletePropertyPhotoCommand(CurrentUserId, id, photoId);
        await _mediator.Send(command, ct);
        return Ok();
    }
}
