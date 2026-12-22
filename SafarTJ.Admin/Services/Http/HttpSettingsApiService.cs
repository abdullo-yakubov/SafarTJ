using SafarTJ.Admin.Models.Settings;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpSettingsApiService(HttpClient http) : BaseHttpService(http), ISettingsApiService
{
    public Task<AppSettingsDto> GetSettingsAsync() =>
        GetAsync<AppSettingsDto>("/admin/settings");

    public Task SaveSettingsAsync(AppSettingsDto settings) =>
        PutAsync("/admin/settings", settings);

    public Task<List<ContentPageDto>> GetContentPagesAsync() =>
        GetAsync<List<ContentPageDto>>("/admin/content/pages");

    public Task<ContentPageDto> GetContentPageAsync(Guid id) =>
        GetAsync<ContentPageDto>($"/admin/content/pages/{id}");

    public Task SaveContentPageAsync(ContentPageDto page) =>
        PutAsync($"/admin/content/pages/{page.Id}", page);
}
