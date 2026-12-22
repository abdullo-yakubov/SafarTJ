using SafarTJ.Admin.Models.AuditLog;
using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpAuditLogApiService(HttpClient http) : BaseHttpService(http), IAuditLogApiService
{
    public Task<PagedResult<AuditLogDto>> GetAuditLogAsync(AuditLogFilter filter) =>
        GetAsync<PagedResult<AuditLogDto>>($"/admin/audit-log?action={filter.Action}&entityType={filter.EntityType}&page={filter.Page}&pageSize={filter.PageSize}");
}
