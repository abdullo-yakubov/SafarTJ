using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Properties;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpPropertiesApiService(HttpClient http) : BaseHttpService(http), IPropertiesApiService
{
    public Task<PagedResult<PropertyDto>> GetPropertiesAsync(PropertyFilter filter) =>
        GetAsync<PagedResult<PropertyDto>>($"/admin/properties?status={filter.Status}&region={filter.Region}&search={filter.Search}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task<PagedResult<PropertyDto>> GetPendingPropertiesAsync(int page, int pageSize) =>
        GetAsync<PagedResult<PropertyDto>>($"/admin/properties/pending?page={page}&pageSize={pageSize}");

    public Task<PropertyDto> GetPropertyAsync(Guid id) =>
        GetAsync<PropertyDto>($"/admin/properties/{id}");

    public Task ModeratePropertyAsync(Guid id, PropertyModerateRequest request) =>
        PatchAsync($"/admin/properties/{id}/moderate", request);
}
