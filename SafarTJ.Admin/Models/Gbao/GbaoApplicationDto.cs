namespace SafarTJ.Admin.Models.Gbao;

public class GbaoApplicationDto
{
    public Guid Id { get; set; }
    public Guid TouristId { get; set; }
    public string TouristName { get; set; } = string.Empty;
    public string TouristEmail { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public DateTime TripStartDate { get; set; }
    public DateTime TripEndDate { get; set; }
    public string? RouteDescription { get; set; }
    public string PassportScanUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "Submitted";
    public string? OperatorComment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GbaoStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? OperatorComment { get; set; }
}

public class GbaoFilter
{
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
