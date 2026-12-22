namespace SafarTJ.Domain.Entities;

public class Route
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Difficulty { get; set; }
    public short? EstimatedDays { get; set; }
    public short? RegionId { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public string Status { get; set; } = RouteStatus.Open;

    public Region? Region { get; set; }
    public ICollection<RoutePoint> RoutePoints { get; set; } = new List<RoutePoint>();
    public ICollection<RouteStatusUpdate> StatusUpdates { get; set; } = new List<RouteStatusUpdate>();
    public ICollection<Tour> Tours { get; set; } = new List<Tour>();
}

public static class RouteStatus
{
    public const string Open = "Open";
    public const string Closed = "Closed";
    public const string Caution = "Caution";
}
