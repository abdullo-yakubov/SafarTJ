namespace SafarTJ.Admin.Models.Reviews;

public class ReviewDto
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorCountry { get; set; }
    public string ObjectName { get; set; } = string.Empty;
    public int RatingCleanliness { get; set; }
    public int RatingLocation { get; set; }
    public int RatingAccuracy { get; set; }
    public int RatingHospitality { get; set; }
    public decimal RatingOverall { get; set; }
    public string? Text { get; set; }
    public string? PartnerReply { get; set; }
    public string Status { get; set; } = "PendingModeration";
    public List<string> PhotoUrls { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}

public class ReviewModerateRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class ReviewFilter
{
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
