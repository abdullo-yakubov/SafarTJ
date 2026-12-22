namespace SafarTJ.Domain.Entities;

public class Tour
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PartnerId { get; set; }
    public Dictionary<string, string> Title { get; set; } = new();
    public Dictionary<string, string> Description { get; set; } = new();
    public Guid? RouteId { get; set; }
    public short DurationDays { get; set; }
    public decimal PricePerPerson { get; set; }
    public short MinGroupSize { get; set; } = 1;
    public short MaxGroupSize { get; set; }
    public string? Includes { get; set; }
    public string? Excludes { get; set; }
    public string Status { get; set; } = TourStatus.Draft;
    public decimal RatingAvg { get; set; }

    public PartnerProfile Partner { get; set; } = null!;
    public Route? Route { get; set; }
    public ICollection<TourDeparture> Departures { get; set; } = new List<TourDeparture>();
    public ICollection<TourItineraryDay> ItineraryDays { get; set; } = new List<TourItineraryDay>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}

public static class TourStatus
{
    public const string Draft = "Draft";
    public const string PendingReview = "PendingReview";
    public const string Published = "Published";
    public const string Rejected = "Rejected";
    public const string Archived = "Archived";
}

public class TourDeparture
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TourId { get; set; }
    public DateOnly StartDate { get; set; }
    public short SeatsTotal { get; set; }
    public short SeatsBooked { get; set; }

    public Tour Tour { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public class TourItineraryDay
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TourId { get; set; }
    public short DayNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Tour Tour { get; set; } = null!;
}
