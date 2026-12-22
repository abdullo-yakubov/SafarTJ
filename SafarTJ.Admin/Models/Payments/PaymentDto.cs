namespace SafarTJ.Admin.Models.Payments;

public class PaymentDto
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string? ProviderTransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TJS";
    public decimal CommissionAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string TouristName { get; set; } = string.Empty;
}

public class PartnerPayoutDto
{
    public Guid PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public decimal PendingBalance { get; set; }
    public decimal TotalPaid { get; set; }
    public DateTime? LastPayoutAt { get; set; }
}

public class DashboardSummaryDto
{
    public int BookingsLast30Days { get; set; }
    public int BookingsChangePercent { get; set; }
    public decimal RevenueLast30Days { get; set; }
    public int RevenueChangePercent { get; set; }
    public int NewPartnersLast30Days { get; set; }
    public int PartnersChangePercent { get; set; }
    public int ActiveListings { get; set; }
    public int ListingsChangePercent { get; set; }
    public int PendingProperties { get; set; }
    public int PendingReviews { get; set; }
    public int PendingGbaoApplications { get; set; }
    public List<BookingChartPoint> BookingsByDay { get; set; } = [];
    public List<RegionChartPoint> BookingsByRegion { get; set; } = [];
    public List<RecentBookingDto> RecentBookings { get; set; } = [];
}

public class BookingChartPoint
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class RegionChartPoint
{
    public string Region { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class RecentBookingDto
{
    public Guid Id { get; set; }
    public string TouristName { get; set; } = string.Empty;
    public string ObjectName { get; set; } = string.Empty;
    public DateTime? CheckIn { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class PaymentFilter
{
    public string? Status { get; set; }
    public string? Provider { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
