using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Gbao;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockGbaoApiService : IGbaoApiService
{
    private readonly List<GbaoApplicationDto> _applications = MockFixtures.GbaoApplications;

    public async Task<PagedResult<GbaoApplicationDto>> GetApplicationsAsync(GbaoFilter filter)
    {
        await Task.Delay(200);
        var query = _applications.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(a => a.Status == filter.Status);

        var total = query.Count();
        var items = query.OrderByDescending(a => a.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<GbaoApplicationDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task<GbaoApplicationDto> GetApplicationAsync(Guid id)
    {
        await Task.Delay(150);
        return _applications.FirstOrDefault(a => a.Id == id) ?? throw new ApiException(404, "Заявка не найдена");
    }

    public async Task UpdateStatusAsync(Guid id, GbaoStatusRequest request)
    {
        await Task.Delay(300);
        var app = _applications.FirstOrDefault(a => a.Id == id) ?? throw new ApiException(404, "Заявка не найдена");
        app.Status = request.Status;
        app.OperatorComment = request.OperatorComment;
    }
}
