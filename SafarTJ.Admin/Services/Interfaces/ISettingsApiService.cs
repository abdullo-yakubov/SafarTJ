using SafarTJ.Admin.Models.Settings;

namespace SafarTJ.Admin.Services.Interfaces;

public interface ISettingsApiService
{
    Task<AppSettingsDto> GetSettingsAsync();
    Task SaveSettingsAsync(AppSettingsDto settings);
    Task<List<ContentPageDto>> GetContentPagesAsync();
    Task<ContentPageDto> GetContentPageAsync(Guid id);
    Task SaveContentPageAsync(ContentPageDto page);
}
