namespace SafarTJ.Domain.Entities;

public class PartnerProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string PartnerType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string VerificationStatus { get; set; } = PartnerVerificationStatus.Pending;
    public string? VerificationDocumentUrl { get; set; }
    public string? PayoutDetails { get; set; }
    public decimal RatingAvg { get; set; }
    public int ReviewsCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public User User { get; set; } = null!;
    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}

public static class PartnerType
{
    public const string GuestHouse = "GuestHouse";
    public const string Guide = "Guide";
    public const string Driver = "Driver";
    public const string YurtCamp = "YurtCamp";
}

public static class PartnerVerificationStatus
{
    public const string Pending = "Pending";
    public const string Verified = "Verified";
    public const string Rejected = "Rejected";
}
