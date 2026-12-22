using SafarTJ.Admin.Models.Auth;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IAuthApiService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task LogoutAsync();
    Task<UserClaims?> GetCurrentUserAsync();
}
