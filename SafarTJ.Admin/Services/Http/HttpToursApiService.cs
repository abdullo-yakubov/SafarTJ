using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Tours;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpToursApiService(HttpClient http) : BaseHttpService(http), IToursApiService
{
    public Task<PagedResult<TourDto>> GetToursAsync(TourFilter filter) =>
        GetAsync<PagedResult<TourDto>>($"/admin/tours?status={filter.Status}&search={filter.Search}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task<TourDto> GetTourAsync(Guid id) =>
        GetAsync<TourDto>($"/admin/tours/{id}");

    public Task ModerateTourAsync(Guid id, string status, string? reason) =>
        PatchAsync($"/admin/properties/{id}/moderate", new { status, reason });
}
