using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using SafarTJ.Application.DTOs;

namespace SafarTJ.Tests.Integration;

public class AuthIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_Returns201()
    {
        var email = $"test_{Guid.NewGuid():N}@example.com";
        var req = new RegisterTouristRequest(email, "Password1A", "John", "Doe", "en");

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", req);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<RegisterResponse>();
        body!.UserId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Returns409()
    {
        var email = $"dup_{Guid.NewGuid():N}@example.com";
        var req = new RegisterTouristRequest(email, "Password1A", "Jane", null, "ru");

        await _client.PostAsJsonAsync("/api/v1/auth/register", req);
        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", req);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_WithInvalidPassword_Returns400()
    {
        var req = new RegisterTouristRequest("weak@example.com", "short", "Test", null, "en");

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", req);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var email = $"login_{Guid.NewGuid():N}@example.com";
        var password = "Password1A";

        await _client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterTouristRequest(email, password, "Login", "Test", "en"));

        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest(email, password));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        body!.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest("nobody@example.com", "wrongpassword"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ForgotPassword_AlwaysReturns200()
    {
        // Should always return 200 to avoid email enumeration
        var response = await _client.PostAsJsonAsync("/api/v1/auth/forgot-password",
            new ForgotPasswordRequest("nonexistent@example.com"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetProfile_WithoutAuth_Returns401()
    {
        var response = await _client.GetAsync("/api/v1/users/me");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetProfile_WithValidToken_Returns200()
    {
        var email = $"profile_{Guid.NewGuid():N}@example.com";
        var password = "Password1A";

        await _client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterTouristRequest(email, password, "Profile", "User", "en"));

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest(email, password));
        var loginBody = await loginResp.Content.ReadFromJsonAsync<LoginResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginBody!.AccessToken);

        var response = await _client.GetAsync("/api/v1/users/me");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}
