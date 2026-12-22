using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Tours;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockToursApiService : IToursApiService
{
    private readonly List<TourDto> _tours = MockFixtures.Tours;

    public async Task<PagedResult<TourDto>> GetToursAsync(TourFilter filter)
    {
        await Task.Delay(200);
        var query = _tours.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(t => t.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(t => t.TitleRu.Contains(filter.Search, StringComparison.OrdinalIgnoreCase)
                || t.TitleEn.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));

        var total = query.Count();
        var items = query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<TourDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task<TourDto> GetTourAsync(Guid id)
    {
        await Task.Delay(150);
        return _tours.FirstOrDefault(t => t.Id == id) ?? throw new ApiException(404, "Тур не найден");
    }

    public async Task ModerateTourAsync(Guid id, string status, string? reason)
    {
        await Task.Delay(300);
        var tour = _tours.FirstOrDefault(t => t.Id == id) ?? throw new ApiException(404, "Тур не найден");
        tour.Status = status;
    }
}
