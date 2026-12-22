using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Users;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpUsersApiService(HttpClient http) : BaseHttpService(http), IUsersApiService
{
    public Task<PagedResult<UserDto>> GetUsersAsync(UserFilter filter) =>
        GetAsync<PagedResult<UserDto>>($"/admin/users?search={filter.Search}&role={filter.Role}&status={filter.Status}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task<UserDto> GetUserAsync(Guid id) =>
        GetAsync<UserDto>($"/admin/users/{id}");

    public Task UpdateUserStatusAsync(Guid id, UserStatusRequest request) =>
        PatchAsync($"/admin/users/{id}/status", request);
}
