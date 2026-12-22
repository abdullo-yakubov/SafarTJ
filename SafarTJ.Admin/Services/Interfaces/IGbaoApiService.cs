using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Gbao;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IGbaoApiService
{
    Task<PagedResult<GbaoApplicationDto>> GetApplicationsAsync(GbaoFilter filter);
    Task<GbaoApplicationDto> GetApplicationAsync(Guid id);
    Task UpdateStatusAsync(Guid id, GbaoStatusRequest request);
}
