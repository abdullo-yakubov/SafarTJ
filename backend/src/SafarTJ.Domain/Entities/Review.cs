namespace SafarTJ.Domain.Entities;

public class Review
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Guid AuthorId { get; set; }
    public short RatingCleanliness { get; set; }
    public short RatingLocation { get; set; }
    public short RatingAccuracy { get; set; }
    public short RatingHospitality { get; set; }
    public decimal RatingOverall { get; set; }
    public string? Text { get; set; }
    public string? PartnerReply { get; set; }
    public string Status { get; set; } = ReviewStatus.PendingModeration;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Booking Booking { get; set; } = null!;
    public User Author { get; set; } = null!;
    public ICollection<ReviewPhoto> Photos { get; set; } = new List<ReviewPhoto>();
}

public static class ReviewStatus
{
    public const string PendingModeration = "PendingModeration";
    public const string Published = "Published";
    public const string Rejected = "Rejected";
}

public class ReviewPhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReviewId { get; set; }
    public string Url { get; set; } = string.Empty;

    public Review Review { get; set; } = null!;
}
