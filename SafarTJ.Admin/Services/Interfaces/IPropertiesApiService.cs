using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Properties;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IPropertiesApiService
{
    Task<PagedResult<PropertyDto>> GetPropertiesAsync(PropertyFilter filter);
    Task<PagedResult<PropertyDto>> GetPendingPropertiesAsync(int page, int pageSize);
    Task<PropertyDto> GetPropertyAsync(Guid id);
    Task ModeratePropertyAsync(Guid id, PropertyModerateRequest request);
}
