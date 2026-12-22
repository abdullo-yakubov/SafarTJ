using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Gbao;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpGbaoApiService(HttpClient http) : BaseHttpService(http), IGbaoApiService
{
    public Task<PagedResult<GbaoApplicationDto>> GetApplicationsAsync(GbaoFilter filter) =>
        GetAsync<PagedResult<GbaoApplicationDto>>($"/admin/gbao-applications?status={filter.Status}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task<GbaoApplicationDto> GetApplicationAsync(Guid id) =>
        GetAsync<GbaoApplicationDto>($"/admin/gbao-applications/{id}");

    public Task UpdateStatusAsync(Guid id, GbaoStatusRequest request) =>
        PatchAsync($"/admin/gbao-applications/{id}", request);
}
