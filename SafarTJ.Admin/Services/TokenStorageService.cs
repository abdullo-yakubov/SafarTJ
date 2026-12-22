using Microsoft.JSInterop;
using SafarTJ.Admin.Models.Auth;
using SafarTJ.Admin.Services.Interfaces;
using System.Text.Json;

namespace SafarTJ.Admin.Services;

public class TokenStorageService(IJSRuntime js) : ITokenStorageService
{
    private const string TokenKey = "safartj_admin_token";
    private const string ClaimsKey = "safartj_admin_claims";

    public async Task SaveTokenAsync(string token) =>
        await js.InvokeVoidAsync("sessionStorage.setItem", TokenKey, token);

    public async Task<string?> GetTokenAsync() =>
        await js.InvokeAsync<string?>("sessionStorage.getItem", TokenKey);

    public async Task SaveClaimsAsync(UserClaims claims) =>
        await js.InvokeVoidAsync("sessionStorage.setItem", ClaimsKey, JsonSerializer.Serialize(claims));

    public async Task<UserClaims?> GetClaimsAsync()
    {
        var json = await js.InvokeAsync<string?>("sessionStorage.getItem", ClaimsKey);
        return json is null ? null : JsonSerializer.Deserialize<UserClaims>(json);
    }

    public async Task ClearAsync()
    {
        await js.InvokeVoidAsync("sessionStorage.removeItem", TokenKey);
        await js.InvokeVoidAsync("sessionStorage.removeItem", ClaimsKey);
    }
}
