using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Reviews;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockReviewsApiService : IReviewsApiService
{
    private readonly List<ReviewDto> _reviews = MockFixtures.Reviews;

    public async Task<PagedResult<ReviewDto>> GetReviewsAsync(ReviewFilter filter)
    {
        await Task.Delay(200);
        var query = _reviews.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(r => r.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(r => r.AuthorName.Contains(filter.Search, StringComparison.OrdinalIgnoreCase)
                || (r.Text?.Contains(filter.Search, StringComparison.OrdinalIgnoreCase) ?? false));

        var total = query.Count();
        var items = query.OrderByDescending(r => r.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<ReviewDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task ModerateReviewAsync(Guid id, ReviewModerateRequest request)
    {
        await Task.Delay(300);
        var review = _reviews.FirstOrDefault(r => r.Id == id) ?? throw new ApiException(404, "Отзыв не найден");
        review.Status = request.Status;
    }
}
