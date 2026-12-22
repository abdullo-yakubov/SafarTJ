using SafarTJ.Admin.Models.Settings;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockSettingsApiService : ISettingsApiService
{
    private AppSettingsDto _settings = MockFixtures.DefaultSettings;
    private readonly List<ContentPageDto> _pages = MockFixtures.ContentPages;

    public async Task<AppSettingsDto> GetSettingsAsync()
    {
        await Task.Delay(150);
        return _settings;
    }

    public async Task SaveSettingsAsync(AppSettingsDto settings)
    {
        await Task.Delay(300);
        _settings = settings;
    }

    public async Task<List<ContentPageDto>> GetContentPagesAsync()
    {
        await Task.Delay(150);
        return _pages;
    }

    public async Task<ContentPageDto> GetContentPageAsync(Guid id)
    {
        await Task.Delay(100);
        return _pages.FirstOrDefault(p => p.Id == id) ?? throw new ApiException(404, "Страница не найдена");
    }

    public async Task SaveContentPageAsync(ContentPageDto page)
    {
        await Task.Delay(300);
        var existing = _pages.FirstOrDefault(p => p.Id == page.Id);
        if (existing != null)
        {
            existing.TitleRu = page.TitleRu;
            existing.TitleEn = page.TitleEn;
            existing.TitleTj = page.TitleTj;
            existing.ContentRu = page.ContentRu;
            existing.ContentEn = page.ContentEn;
            existing.ContentTj = page.ContentTj;
            existing.UpdatedAt = DateTime.UtcNow;
        }
    }
}
