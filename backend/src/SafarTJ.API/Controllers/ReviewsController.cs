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
public class ReviewsController : ControllerBase
{
    private readonly IApplicationDbContext _db;
    private readonly IMapper _mapper;

    public ReviewsController(IApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    private Guid CurrentUserId => User.Identity?.IsAuthenticated == true
        ? Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        : Guid.Empty;

    [HttpGet("properties/{propertyId:guid}/reviews")]
    public async Task<IActionResult> GetPropertyReviews(Guid propertyId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var query = _db.Reviews
            .Include(r => r.Author)
            .Include(r => r.Photos)
            .Where(r => r.Status == ReviewStatus.Published && r.Booking.PropertyId == propertyId);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return Ok(new PagedResult<ReviewDto>(_mapper.Map<List<ReviewDto>>(items), total, page, pageSize));
    }

    [HttpPost("bookings/{bookingId:guid}/review")]
    [Authorize(Roles = "Tourist")]
    public async Task<IActionResult> CreateReview(Guid bookingId, [FromBody] CreateReviewRequest req, CancellationToken ct)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId && b.TouristId == CurrentUserId, ct)
            ?? throw new NotFoundException("Booking", bookingId);

        if (booking.Status != BookingStatus.CompletedTrip)
            throw new BusinessRuleException("Reviews can only be submitted for completed trips.");

        if (await _db.Reviews.AnyAsync(r => r.BookingId == bookingId, ct))
            throw new ConflictException("A review already exists for this booking.");

        var overall = (req.RatingCleanliness + req.RatingLocation + req.RatingAccuracy + req.RatingHospitality) / 4m;
        var review = new Review
        {
            BookingId = bookingId,
            AuthorId = CurrentUserId,
            RatingCleanliness = req.RatingCleanliness,
            RatingLocation = req.RatingLocation,
            RatingAccuracy = req.RatingAccuracy,
            RatingHospitality = req.RatingHospitality,
            RatingOverall = Math.Round(overall, 1),
            Text = req.Text,
            Status = ReviewStatus.PendingModeration
        };
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync(ct);
        return StatusCode(201, _mapper.Map<ReviewDto>(review));
    }

    [HttpPost("reviews/{reviewId:guid}/reply")]
    [Authorize(Roles = "Partner")]
    public async Task<IActionResult> Reply(Guid reviewId, [FromBody] ReplyReviewRequest req, CancellationToken ct)
    {
        var review = await _db.Reviews.Include(r => r.Booking).FirstOrDefaultAsync(r => r.Id == reviewId, ct)
            ?? throw new NotFoundException("Review", reviewId);

        if (review.PartnerReply != null)
            throw new BusinessRuleException("A reply has already been posted.");

        // Verify partner owns the property
        var partner = await _db.PartnerProfiles.FirstOrDefaultAsync(p => p.UserId == CurrentUserId, ct);
        var isOwner = review.Booking.PropertyId.HasValue &&
            await _db.Properties.AnyAsync(p => p.Id == review.Booking.PropertyId && p.PartnerId == partner!.Id, ct);
        if (!isOwner) throw new ForbiddenException();

        review.PartnerReply = req.Reply;
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPatch("admin/reviews/{reviewId:guid}/moderate")]
    [Authorize(Roles = "Moderator,Admin")]
    public async Task<IActionResult> Moderate(Guid reviewId, [FromBody] ModerateReviewRequest req, CancellationToken ct)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct)
            ?? throw new NotFoundException("Review", reviewId);

        review.Status = req.Status;
        await _db.SaveChangesAsync(ct);
        return Ok();
    }
}
