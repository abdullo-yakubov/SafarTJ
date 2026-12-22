using SafarTJ.Admin.Services;
using SafarTJ.Admin.Services.Interfaces;
using Microsoft.AspNetCore.Components;

namespace SafarTJ.Admin.Shared.Handlers;

public class AuthorizationMessageHandler(
    ITokenStorageService tokenStorage,
    NavigationManager nav) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await tokenStorage.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            // Clear stored credentials and redirect to login
            await tokenStorage.ClearAsync();
            nav.NavigateTo("/login", forceLoad: false);
        }

        return response;
    }
}
