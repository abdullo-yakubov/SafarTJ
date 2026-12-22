using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafarTJ.Application.Bookings.Commands;
using SafarTJ.Application.Bookings.Queries;
using SafarTJ.Application.DTOs;
using System.Security.Claims;

namespace SafarTJ.API.Controllers;

[ApiController]
[Route("api/v1/bookings")]
[Authorize]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("global")]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<CreateBookingRequest> _validator;

    public BookingsController(IMediator mediator, IValidator<CreateBookingRequest> validator)
    {
        _mediator = mediator;
        _validator = validator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole("Admin");

    [HttpPost]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> Create(
        [FromBody] CreateBookingRequest req,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken ct)
    {
        if (string.IsNullOrEmpty(idempotencyKey))
        {
            throw new Domain.Exceptions.ValidationException("Idempotency-Key", "Idempotency-Key header is required.");
        }

        var validationResult = await _validator.ValidateAsync(req, ct);
        if (!validationResult.IsValid)
        {
            throw new FluentValidation.ValidationException(validationResult.Errors);
        }

        var command = new CreateBookingCommand(
            req.BookingType,
            req.PropertyId,
            req.TourDepartureId,
            CurrentUserId,
            req.CheckIn,
            req.CheckOut,
            req.GuestsCount,
            req.GuestComment
        );
        var result = await _mediator.Send(command, ct);
        return StatusCode(201, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var query = new GetBookingByIdQuery(id, CurrentUserId, IsAdmin);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelBookingRequest req, CancellationToken ct)
    {
        var command = new CancelBookingCommand(id, CurrentUserId, IsAdmin, req.Reason);
        await _mediator.Send(command, ct);
        return Ok();
    }

    [HttpPost("{id:guid}/confirm-payment")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> ConfirmPayment(Guid id, CancellationToken ct)
    {
        var command = new ConfirmBookingPaymentCommand(id, CurrentUserId);
        var result = await _mediator.Send(command, ct);
        return Ok(result);
    }
}

[ApiController]
[Route("api/v1/partners/me/bookings")]
[Authorize(Roles = "Partner")]
public class PartnerBookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PartnerBookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetPartnerBookings([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var query = new GetPartnerBookingsQuery(CurrentUserId, page, pageSize);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }
}
