namespace SafarTJ.Domain.Entities;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string BookingType { get; set; } = string.Empty;
    public Guid? PropertyId { get; set; }
    public Guid? TourDepartureId { get; set; }
    public Guid TouristId { get; set; }
    public DateOnly? CheckIn { get; set; }
    public DateOnly? CheckOut { get; set; }
    public short GuestsCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "TJS";
    public string Status { get; set; } = BookingStatus.Pending;
    public DateTimeOffset? HoldExpiresAt { get; set; }
    public string? GuestComment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Property? Property { get; set; }
    public TourDeparture? TourDeparture { get; set; }
    public User Tourist { get; set; } = null!;
    public ICollection<BookingStatusHistory> StatusHistory { get; set; } = new List<BookingStatusHistory>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public Review? Review { get; set; }
}

public static class BookingType
{
    public const string Property = "Property";
    public const string Tour = "Tour";
}

public static class BookingStatus
{
    public const string Pending = "Pending";
    public const string AwaitingPayment = "AwaitingPayment";
    public const string Confirmed = "Confirmed";
    public const string CompletedTrip = "CompletedTrip";
    public const string Cancelled = "Cancelled";
    public const string Expired = "Expired";
    public const string Refunded = "Refunded";
}

public class BookingStatusHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid? ChangedBy { get; set; }
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? Comment { get; set; }

    public Booking Booking { get; set; } = null!;
    public User? Changer { get; set; }
}
