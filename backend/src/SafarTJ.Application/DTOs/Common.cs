namespace SafarTJ.Application.DTOs;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
};

public record MultilingualText(string? Ru, string? En, string? Tj)
{
    public Dictionary<string, string> ToDictionary()
    {
        var d = new Dictionary<string, string>();
        if (Ru != null) d["ru"] = Ru;
        if (En != null) d["en"] = En;
        if (Tj != null) d["tj"] = Tj;
        return d;
    }

    public static MultilingualText FromDictionary(Dictionary<string, string> d) => new(
        d.GetValueOrDefault("ru"),
        d.GetValueOrDefault("en"),
        d.GetValueOrDefault("tj")
    );
}

public record GeoPoint(double Lat, double Lng);
