using Microsoft.AspNetCore.Components.Authorization;
using SafarTJ.Admin.Models.Auth;
using SafarTJ.Admin.Services.Interfaces;
using System.Security.Claims;

namespace SafarTJ.Admin.Services;

public class AdminAuthStateProvider(ITokenStorageService tokenStorage) : AuthenticationStateProvider
{
    private UserClaims? _currentUser;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        _currentUser ??= await tokenStorage.GetClaimsAsync();

        if (_currentUser is null)
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _currentUser.UserId),
            new(ClaimTypes.Email, _currentUser.Email),
            new(ClaimTypes.Name, _currentUser.FirstName + " " + _currentUser.LastName)
        };
        claims.AddRange(_currentUser.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var identity = new ClaimsIdentity(claims, "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public void NotifyLogin(UserClaims user)
    {
        _currentUser = user;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void NotifyLogout()
    {
        _currentUser = null;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
