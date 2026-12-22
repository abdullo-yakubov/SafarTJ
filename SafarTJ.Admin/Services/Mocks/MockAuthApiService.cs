using SafarTJ.Admin.Models.Auth;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockAuthApiService(ITokenStorageService tokenStorage) : IAuthApiService
{
    private static readonly Dictionary<string, (string Password, UserClaims Claims)> Users = new()
    {
        ["admin@safartj.com"] = ("Admin1234!", new UserClaims
        {
            UserId = "00000000-0000-0000-0000-000000000001",
            Email = "admin@safartj.com",
            FirstName = "Алишер",
            LastName = "Каримов",
            Roles = ["Admin"],
            AvatarUrl = null
        }),
        ["moderator@safartj.com"] = ("Moder1234!", new UserClaims
        {
            UserId = "00000000-0000-0000-0000-000000000002",
            Email = "moderator@safartj.com",
            FirstName = "Зарина",
            LastName = "Назарова",
            Roles = ["Moderator"],
            AvatarUrl = null
        })
    };

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        await Task.Delay(300);
        if (Users.TryGetValue(request.Email.ToLower(), out var entry) && entry.Password == request.Password)
        {
            var token = "mock_jwt_" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(
                System.Text.Json.JsonSerializer.Serialize(entry.Claims)));
            await tokenStorage.SaveTokenAsync(token);
            await tokenStorage.SaveClaimsAsync(entry.Claims);
            return new LoginResponse { AccessToken = token, RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(30) };
        }
        throw new ApiException(401, "Неверный email или пароль");
    }

    public async Task LogoutAsync()
    {
        await tokenStorage.ClearAsync();
    }

    public async Task<UserClaims?> GetCurrentUserAsync()
    {
        return await tokenStorage.GetClaimsAsync();
    }
}
