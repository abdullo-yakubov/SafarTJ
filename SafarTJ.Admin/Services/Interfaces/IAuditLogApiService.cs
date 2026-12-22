using SafarTJ.Admin.Models.AuditLog;
using SafarTJ.Admin.Models.Common;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IAuditLogApiService
{
    Task<PagedResult<AuditLogDto>> GetAuditLogAsync(AuditLogFilter filter);
}
