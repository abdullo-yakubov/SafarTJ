using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Users;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IUsersApiService
{
    Task<PagedResult<UserDto>> GetUsersAsync(UserFilter filter);
    Task<UserDto> GetUserAsync(Guid id);
    Task UpdateUserStatusAsync(Guid id, UserStatusRequest request);
}
