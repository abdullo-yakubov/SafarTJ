using NetTopologySuite.Geometries;

namespace SafarTJ.Domain.Entities;

public class Location
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public short RegionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public Point Geom { get; set; } = null!;
    public string? Description { get; set; }
    public string? PhotoUrl { get; set; }
    public bool Verified { get; set; }
    public Guid? CreatedBy { get; set; }

    public Region Region { get; set; } = null!;
    public User? Creator { get; set; }
    public ICollection<RoutePoint> RoutePoints { get; set; } = new List<RoutePoint>();
}

public static class LocationType
{
    public const string Attraction = "Attraction";
    public const string GasStation = "GasStation";
    public const string Toilet = "Toilet";
    public const string BorderPost = "BorderPost";
    public const string Medical = "Medical";
    public const string CellSignal = "CellSignal";
    public const string Viewpoint = "Viewpoint";
}
