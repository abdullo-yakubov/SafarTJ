using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Reviews;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IReviewsApiService
{
    Task<PagedResult<ReviewDto>> GetReviewsAsync(ReviewFilter filter);
    Task ModerateReviewAsync(Guid id, ReviewModerateRequest request);
}
