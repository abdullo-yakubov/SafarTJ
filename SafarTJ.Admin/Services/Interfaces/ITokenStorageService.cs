using SafarTJ.Admin.Models.Auth;

namespace SafarTJ.Admin.Services.Interfaces;

public interface ITokenStorageService
{
    Task SaveTokenAsync(string token);
    Task<string?> GetTokenAsync();
    Task SaveClaimsAsync(UserClaims claims);
    Task<UserClaims?> GetClaimsAsync();
    Task ClearAsync();
}
