namespace SafarTJ.Admin.Models.Settings;

public class AppSettingsDto
{
    public decimal CommissionPercent { get; set; } = 12;
    public int SoftHoldMinutes { get; set; } = 15;
    public List<string> SupportedLanguages { get; set; } = ["ru", "en", "tj"];
    public decimal UsdRate { get; set; } = 10.9m;
    public decimal EurRate { get; set; } = 11.8m;
    public Dictionary<string, bool> FeatureFlags { get; set; } = new()
    {
        ["Chat"] = false,
        ["PushNotifications"] = false,
        ["DirectGbaoIntegration"] = false,
        ["PartnerPromotion"] = false
    };
}

public class ContentPageDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string TitleRu { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string TitleTj { get; set; } = string.Empty;
    public string ContentRu { get; set; } = string.Empty;
    public string ContentEn { get; set; } = string.Empty;
    public string ContentTj { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
