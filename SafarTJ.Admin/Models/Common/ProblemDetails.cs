namespace SafarTJ.Admin.Models.Common;

public class ProblemDetails
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Status { get; set; }
    public string Detail { get; set; } = string.Empty;
    public Dictionary<string, List<string>>? Errors { get; set; }
    public string? TraceId { get; set; }

    public string GetErrorSummary()
    {
        if (Errors is { Count: > 0 })
            return string.Join("; ", Errors.SelectMany(e => e.Value));
        return Detail.Length > 0 ? Detail : Title;
    }
}
