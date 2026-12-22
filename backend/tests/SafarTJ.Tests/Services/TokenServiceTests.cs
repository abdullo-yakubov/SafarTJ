using FluentAssertions;
using Microsoft.Extensions.Configuration;
using SafarTJ.Domain.Entities;
using SafarTJ.Infrastructure.Services;
using System.IdentityModel.Tokens.Jwt;

namespace SafarTJ.Tests.Services;

public class TokenServiceTests
{
    private readonly TokenService _service;

    public TokenServiceTests()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-super-secret-jwt-key-min-32-chars!",
                ["Jwt:Issuer"] = "SafarTJ",
                ["Jwt:Audience"] = "SafarTJUsers",
                ["Jwt:ExpirationMinutes"] = "15"
            })
            .Build();
        _service = new TokenService(config);
    }

    [Fact]
    public void GenerateAccessToken_ReturnsValidJwt()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "test@test.com", FirstName = "John" };
        var roles = new List<string> { "Tourist" };

        var token = _service.GenerateAccessToken(user, roles);

        token.Should().NotBeNullOrWhiteSpace();
        var handler = new JwtSecurityTokenHandler();
        handler.CanReadToken(token).Should().BeTrue();

        var jwt = handler.ReadJwtToken(token);
        jwt.Issuer.Should().Be("SafarTJ");
        jwt.Claims.Should().Contain(c => c.Value == "Tourist");
    }

    [Fact]
    public void GenerateRefreshToken_ReturnsDifferentTokensEachCall()
    {
        var (token1, hash1) = _service.GenerateRefreshToken();
        var (token2, hash2) = _service.GenerateRefreshToken();

        token1.Should().NotBe(token2);
        hash1.Should().NotBe(hash2);
    }

    [Fact]
    public void GenerateRefreshToken_HashIsBase64()
    {
        var (_, hash) = _service.GenerateRefreshToken();
        var bytes = Convert.FromBase64String(hash);
        bytes.Should().NotBeEmpty();
    }

    [Fact]
    public void GenerateAccessToken_ContainsSubjectClaim()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "sub@test.com", FirstName = "Sub" };

        var token = _service.GenerateAccessToken(user, []);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        jwt.Claims.Should().Contain(c =>
            c.Type == JwtRegisteredClaimNames.Sub && c.Value == userId.ToString());
    }
}
