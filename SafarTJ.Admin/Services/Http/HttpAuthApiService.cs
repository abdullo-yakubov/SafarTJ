using SafarTJ.Admin.Models.Auth;
using SafarTJ.Admin.Services.Interfaces;
using System.Net.Http.Json;

namespace SafarTJ.Admin.Services.Http;

public class HttpAuthApiService(HttpClient http, ITokenStorageService tokenStorage) : IAuthApiService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var response = await http.PostAsJsonAsync("/auth/login", request);
        if (!response.IsSuccessStatusCode)
            throw new ApiException((int)response.StatusCode, "Неверный email или пароль");

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>()
            ?? throw new ApiException(500, "Пустой ответ от сервера");
        await tokenStorage.SaveTokenAsync(result.AccessToken);
        return result;
    }

    public async Task LogoutAsync()
    {
        try { await http.PostAsync("/auth/logout", null); }
        catch { /* best effort */ }
        await tokenStorage.ClearAsync();
    }

    public async Task<UserClaims?> GetCurrentUserAsync()
    {
        return await tokenStorage.GetClaimsAsync();
    }
}
