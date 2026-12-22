using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Tours;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IToursApiService
{
    Task<PagedResult<TourDto>> GetToursAsync(TourFilter filter);
    Task<TourDto> GetTourAsync(Guid id);
    Task ModerateTourAsync(Guid id, string status, string? reason);
}
