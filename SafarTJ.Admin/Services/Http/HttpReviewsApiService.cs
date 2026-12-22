using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Reviews;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpReviewsApiService(HttpClient http) : BaseHttpService(http), IReviewsApiService
{
    public Task<PagedResult<ReviewDto>> GetReviewsAsync(ReviewFilter filter) =>
        GetAsync<PagedResult<ReviewDto>>($"/admin/reviews?status={filter.Status}&search={filter.Search}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task ModerateReviewAsync(Guid id, ReviewModerateRequest request) =>
        PatchAsync($"/admin/reviews/{id}/moderate", request);
}
