namespace SafarTJ.Admin.Models.Properties;

public class PropertyDto
{
    public Guid Id { get; set; }
    public Guid PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string TitleRu { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public string Currency { get; set; } = "TJS";
    public int Capacity { get; set; }
    public string Status { get; set; } = "Draft";
    public decimal RatingAvg { get; set; }
    public int ReviewsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CoverPhotoUrl { get; set; }
    public string DescriptionRu { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;
    public string? AddressText { get; set; }
    public string CancellationPolicy { get; set; } = "Moderate";
    public int MinNights { get; set; } = 1;
    public List<string> Amenities { get; set; } = [];
    public List<string> PhotoUrls { get; set; } = [];
}

public class PropertyModerateRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class PropertyFilter
{
    public string? Status { get; set; }
    public string? Region { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
