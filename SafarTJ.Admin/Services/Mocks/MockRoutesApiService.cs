using SafarTJ.Admin.Models.Routes;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockRoutesApiService : IRoutesApiService
{
    private readonly List<RouteDto> _routes = MockFixtures.Routes;
    private readonly List<LocationDto> _pending = MockFixtures.PendingLocations;

    public async Task<List<RouteDto>> GetRoutesAsync()
    {
        await Task.Delay(200);
        return _routes;
    }

    public async Task<RouteDto> GetRouteAsync(Guid id)
    {
        await Task.Delay(150);
        return _routes.FirstOrDefault(r => r.Id == id) ?? throw new ApiException(404, "Маршрут не найден");
    }

    public async Task<List<LocationDto>> GetPendingLocationsAsync()
    {
        await Task.Delay(200);
        return _pending.Where(l => !l.Verified).ToList();
    }

    public async Task VerifyLocationAsync(Guid id, bool verified)
    {
        await Task.Delay(200);
        var loc = _pending.FirstOrDefault(l => l.Id == id);
        if (loc != null) loc.Verified = verified;
    }
}
