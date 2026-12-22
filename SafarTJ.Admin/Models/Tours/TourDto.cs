namespace SafarTJ.Admin.Models.Tours;

public class TourDto
{
    public Guid Id { get; set; }
    public Guid PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string TitleRu { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal PricePerPerson { get; set; }
    public int MinGroupSize { get; set; }
    public int MaxGroupSize { get; set; }
    public string Status { get; set; } = "Draft";
    public decimal RatingAvg { get; set; }
    public List<TourDepartureDto> Departures { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}

public class TourDepartureDto
{
    public Guid Id { get; set; }
    public Guid TourId { get; set; }
    public DateTime StartDate { get; set; }
    public int SeatsTotal { get; set; }
    public int SeatsBooked { get; set; }
    public int SeatsAvailable => SeatsTotal - SeatsBooked;
}

public class TourFilter
{
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}
