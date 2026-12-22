using SafarTJ.Admin.Models.Routes;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpRoutesApiService(HttpClient http) : BaseHttpService(http), IRoutesApiService
{
    public Task<List<RouteDto>> GetRoutesAsync() =>
        GetAsync<List<RouteDto>>("/routes");

    public Task<RouteDto> GetRouteAsync(Guid id) =>
        GetAsync<RouteDto>($"/routes/{id}");

    public Task<List<LocationDto>> GetPendingLocationsAsync() =>
        GetAsync<List<LocationDto>>("/admin/locations/pending");

    public Task VerifyLocationAsync(Guid id, bool verified) =>
        PatchAsync($"/admin/locations/{id}/verify", new { verified });
}
