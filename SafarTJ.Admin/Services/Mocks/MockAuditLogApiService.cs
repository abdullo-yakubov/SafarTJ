using SafarTJ.Admin.Models.AuditLog;
using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockAuditLogApiService : IAuditLogApiService
{
    private readonly List<AuditLogDto> _logs = MockFixtures.AuditLogs;

    public async Task<PagedResult<AuditLogDto>> GetAuditLogAsync(AuditLogFilter filter)
    {
        await Task.Delay(200);
        var query = _logs.AsEnumerable();

        if (filter.UserId.HasValue)
            query = query.Where(l => l.UserId == filter.UserId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Action))
            query = query.Where(l => l.Action.Contains(filter.Action, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter.EntityType))
            query = query.Where(l => l.EntityType == filter.EntityType);

        if (filter.DateFrom.HasValue)
            query = query.Where(l => l.CreatedAt >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            query = query.Where(l => l.CreatedAt <= filter.DateTo.Value);

        var total = query.Count();
        var items = query.OrderByDescending(l => l.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<AuditLogDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }
}
