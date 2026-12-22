using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Users;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockUsersApiService : IUsersApiService
{
    private readonly List<UserDto> _users = MockFixtures.Users;

    public async Task<PagedResult<UserDto>> GetUsersAsync(UserFilter filter)
    {
        await Task.Delay(200);
        var query = _users.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(u => u.FullName.Contains(filter.Search, StringComparison.OrdinalIgnoreCase)
                || u.Email.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter.Role))
            query = query.Where(u => u.Roles.Contains(filter.Role));

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(u => u.Status == filter.Status);

        var total = query.Count();
        var items = query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<UserDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task<UserDto> GetUserAsync(Guid id)
    {
        await Task.Delay(150);
        return _users.FirstOrDefault(u => u.Id == id) ?? throw new ApiException(404, "Пользователь не найден");
    }

    public async Task UpdateUserStatusAsync(Guid id, UserStatusRequest request)
    {
        await Task.Delay(200);
        var user = _users.FirstOrDefault(u => u.Id == id) ?? throw new ApiException(404, "Пользователь не найден");
        user.Status = request.Status;
    }
}
