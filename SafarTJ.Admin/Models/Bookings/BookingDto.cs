namespace SafarTJ.Admin.Models.Bookings;

public class BookingDto
{
    public Guid Id { get; set; }
    public string BookingType { get; set; } = "Property";
    public Guid? PropertyId { get; set; }
    public string? PropertyTitle { get; set; }
    public Guid? TourDepartureId { get; set; }
    public string? TourTitle { get; set; }
    public Guid TouristId { get; set; }
    public string TouristName { get; set; } = string.Empty;
    public string TouristEmail { get; set; } = string.Empty;
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int GuestsCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "TJS";
    public string Status { get; set; } = "Pending";
    public DateTime? HoldExpiresAt { get; set; }
    public string? GuestComment { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BookingStatusHistoryDto> StatusHistory { get; set; } = [];
    public PaymentInfoDto? Payment { get; set; }
}

public class BookingStatusHistoryDto
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ChangedBy { get; set; }
    public DateTime ChangedAt { get; set; }
    public string? Comment { get; set; }
}

public class PaymentInfoDto
{
    public Guid Id { get; set; }
    public string Provider { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal CommissionAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class BookingCancelRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class BookingFilter
{
    public string? Status { get; set; }
    public string? Region { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
