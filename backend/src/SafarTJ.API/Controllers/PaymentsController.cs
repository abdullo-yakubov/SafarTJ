using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;
using SafarTJ.Domain.Exceptions;
using SafarTJ.Infrastructure.Services;
using System.Security.Claims;

namespace SafarTJ.API.Controllers;

[ApiController]
[Route("api/v1/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;
    private readonly PaymentProviderFactory _paymentFactory;

    public PaymentsController(IApplicationDbContext db, IMapper mapper, PaymentProviderFactory paymentFactory)
    {
        _db = db;
        _mapper = mapper;
        _paymentFactory = paymentFactory;
    }

    private Guid CurrentUserId => User.Identity?.IsAuthenticated == true
        ? Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        : Guid.Empty;

    [HttpPost("{bookingId:guid}/initiate")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> Initiate(Guid bookingId, [FromBody] InitiatePaymentRequest req, CancellationToken ct)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId && b.TouristId == CurrentUserId, ct)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.AwaitingPayment)
            throw new BusinessRuleException("Booking is not in a payable state.");

        var idempotencyKey = $"{bookingId}-{req.Provider}";

        var provider = _paymentFactory.GetProvider(req.Provider);
        var result = await provider.InitiateAsync(new(
            bookingId, booking.TotalPrice, booking.Currency, idempotencyKey,
            $"{Request.Scheme}://{Request.Host}/api/v1/bookings/{bookingId}/confirm-payment"), ct);

        var commissionRate = 0.12m;
        var payment = new Payment
        {
            BookingId = booking.Id,
            Provider = req.Provider,
            ProviderTransactionId = result.ProviderTransactionId,
            Amount = booking.TotalPrice,
            Currency = booking.Currency,
            CommissionAmount = Math.Round(booking.TotalPrice * commissionRate, 2),
            Status = PaymentStatus.Initiated,
            IdempotencyKey = idempotencyKey
        };
        _db.Payments.Add(payment);

        booking.Status = BookingStatus.AwaitingPayment;
        await _db.SaveChangesAsync(ct);

        return Ok(new InitiatePaymentResponse(result.PaymentUrl, payment.Id));
    }

    [HttpPost("webhook/stripe")]
    public async Task<IActionResult> StripeWebhook(CancellationToken ct)
    {
        // MOCK IMPLEMENTATION — validate Stripe signature and process event
        var payload = await new StreamReader(Request.Body).ReadToEndAsync(ct);
        var signature = Request.Headers["Stripe-Signature"].ToString();

        var provider = _paymentFactory.GetProvider("Stripe");
        var isValid = await provider.ValidateWebhookSignatureAsync(payload, signature);
        if (!isValid) return Unauthorized();

        // TODO: parse event type and update payment/booking status accordingly
        return Ok();
    }

    [HttpPost("webhook/kortimilli")]
    public async Task<IActionResult> KortiMilliWebhook(CancellationToken ct)
    {
        // MOCK IMPLEMENTATION — validate KortiMilli signature and process event
        var payload = await new StreamReader(Request.Body).ReadToEndAsync(ct);
        var signature = Request.Headers["X-KortiMilli-Signature"].ToString();

        var provider = _paymentFactory.GetProvider("KortiMilli");
        var isValid = await provider.ValidateWebhookSignatureAsync(payload, signature);
        if (!isValid) return Unauthorized();

        return Ok();
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var payment = await _db.Payments.Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("Payment", id);

        if (!User.IsInRole("Admin") && payment.Booking.TouristId != CurrentUserId)
            throw new ForbiddenException();

        return Ok(_mapper.Map<PaymentDto>(payment));
    }
}
