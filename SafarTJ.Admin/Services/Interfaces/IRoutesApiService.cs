using SafarTJ.Admin.Models.Routes;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IRoutesApiService
{
    Task<List<RouteDto>> GetRoutesAsync();
    Task<RouteDto> GetRouteAsync(Guid id);
    Task<List<LocationDto>> GetPendingLocationsAsync();
    Task VerifyLocationAsync(Guid id, bool verified);
}
