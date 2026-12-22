using NetTopologySuite.Geometries;

namespace SafarTJ.Domain.Entities;

public class RoutePoint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RouteId { get; set; }
    public Guid? LocationId { get; set; }
    public short SequenceOrder { get; set; }
    public Point? Geom { get; set; }
    public string? Notes { get; set; }

    public Route Route { get; set; } = null!;
    public Location? Location { get; set; }
}

public class RouteStatusUpdate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RouteId { get; set; }
    public Guid ReportedBy { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Route Route { get; set; } = null!;
    public User Reporter { get; set; } = null!;
}
