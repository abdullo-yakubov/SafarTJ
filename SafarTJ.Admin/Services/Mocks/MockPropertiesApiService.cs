using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Properties;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockPropertiesApiService : IPropertiesApiService
{
    private readonly List<PropertyDto> _properties = MockFixtures.Properties;

    public async Task<PagedResult<PropertyDto>> GetPropertiesAsync(PropertyFilter filter)
    {
        await Task.Delay(200);
        var query = _properties.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(p => p.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.Region))
            query = query.Where(p => p.Region == filter.Region);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.TitleRu.Contains(filter.Search, StringComparison.OrdinalIgnoreCase)
                || p.TitleEn.Contains(filter.Search, StringComparison.OrdinalIgnoreCase)
                || p.PartnerName.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));

        var total = query.Count();
        var items = query.OrderByDescending(p => p.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<PropertyDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task<PagedResult<PropertyDto>> GetPendingPropertiesAsync(int page, int pageSize)
    {
        return await GetPropertiesAsync(new PropertyFilter { Status = "PendingReview", Page = page, PageSize = pageSize });
    }

    public async Task<PropertyDto> GetPropertyAsync(Guid id)
    {
        await Task.Delay(150);
        return _properties.FirstOrDefault(p => p.Id == id) ?? throw new ApiException(404, "Объект не найден");
    }

    public async Task ModeratePropertyAsync(Guid id, PropertyModerateRequest request)
    {
        await Task.Delay(300);
        var prop = _properties.FirstOrDefault(p => p.Id == id) ?? throw new ApiException(404, "Объект не найден");
        prop.Status = request.Status;
    }
}
