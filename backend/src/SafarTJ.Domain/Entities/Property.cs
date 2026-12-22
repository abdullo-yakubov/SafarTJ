using NetTopologySuite.Geometries;

namespace SafarTJ.Domain.Entities;

public class Property
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PartnerId { get; set; }
    public string Type { get; set; } = string.Empty;
    public Dictionary<string, string> Title { get; set; } = new();
    public Dictionary<string, string> Description { get; set; } = new();
    public short? RegionId { get; set; }
    public Point Geom { get; set; } = null!;
    public string? AddressText { get; set; }
    public decimal PricePerNight { get; set; }
    public string Currency { get; set; } = "TJS";
    public short Capacity { get; set; }
    public short MinNights { get; set; } = 1;
    public string CancellationPolicy { get; set; } = CancellationPolicyType.Moderate;
    public string Status { get; set; } = PropertyStatus.Draft;
    public decimal RatingAvg { get; set; }
    public int ReviewsCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    public PartnerProfile Partner { get; set; } = null!;
    public Region? Region { get; set; }
    public ICollection<PropertyPhoto> Photos { get; set; } = new List<PropertyPhoto>();
    public ICollection<PropertyAmenity> PropertyAmenities { get; set; } = new List<PropertyAmenity>();
    public ICollection<PropertyAvailability> Availabilities { get; set; } = new List<PropertyAvailability>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}

public static class PropertyType
{
    public const string GuestHouse = "GuestHouse";
    public const string Hostel = "Hostel";
    public const string Yurt = "Yurt";
    public const string Hotel = "Hotel";
}

public static class PropertyStatus
{
    public const string Draft = "Draft";
    public const string PendingReview = "PendingReview";
    public const string Published = "Published";
    public const string Rejected = "Rejected";
    public const string Archived = "Archived";
}

public static class CancellationPolicyType
{
    public const string Flexible = "Flexible";
    public const string Moderate = "Moderate";
    public const string Strict = "Strict";
}
