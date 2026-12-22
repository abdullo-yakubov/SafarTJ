namespace SafarTJ.Admin.Models.Routes;

public class RouteDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Difficulty { get; set; } = "Medium";
    public int EstimatedDays { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public string Status { get; set; } = "Open";
    public string Region { get; set; } = string.Empty;
    public List<RouteStatusUpdateDto> StatusUpdates { get; set; } = [];
}

public class RouteStatusUpdateDto
{
    public Guid Id { get; set; }
    public string ReportedBy { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LocationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string? Description { get; set; }
    public bool Verified { get; set; }
    public DateTime CreatedAt { get; set; }
}
