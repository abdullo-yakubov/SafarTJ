namespace SafarTJ.Domain.Entities;

public class GbaoPermitApplication
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TouristId { get; set; }
    public string PassportNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public DateOnly TripStartDate { get; set; }
    public DateOnly TripEndDate { get; set; }
    public string? RouteDescription { get; set; }
    public string PassportScanUrl { get; set; } = string.Empty;
    public string Status { get; set; } = GbaoStatus.Submitted;
    public string? OperatorComment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public User Tourist { get; set; } = null!;
}

public static class GbaoStatus
{
    public const string Submitted = "Submitted";
    public const string InReview = "InReview";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
}
