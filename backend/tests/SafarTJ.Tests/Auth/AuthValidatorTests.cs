using FluentAssertions;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Validators;

namespace SafarTJ.Tests.Auth;

public class AuthValidatorTests
{
    private readonly RegisterTouristValidator _touristValidator = new();
    private readonly RegisterPartnerValidator _partnerValidator = new();

    [Theory]
    [InlineData("test@example.com", "Password1", "John", true)]
    [InlineData("", "Password1", "John", false)]
    [InlineData("not-an-email", "Password1", "John", false)]
    [InlineData("test@example.com", "short", "John", false)]
    [InlineData("test@example.com", "nouppercase1", "John", false)]
    [InlineData("test@example.com", "NoDigitHere", "John", false)]
    [InlineData("test@example.com", "Password1", "", false)]
    public async Task RegisterTouristValidator_ValidatesCorrectly(
        string email, string password, string firstName, bool expectedValid)
    {
        var req = new RegisterTouristRequest(email, password, firstName, null, "en");
        var result = await _touristValidator.ValidateAsync(req);
        result.IsValid.Should().Be(expectedValid);
    }

    [Theory]
    [InlineData("partner@example.com", "Pass1word", "My Guesthouse", "GuestHouse", true)]
    [InlineData("partner@example.com", "Pass1word", "My Guesthouse", "InvalidType", false)]
    [InlineData("partner@example.com", "Pass1word", "", "GuestHouse", false)]
    [InlineData("", "Pass1word", "Business", "Guide", false)]
    public async Task RegisterPartnerValidator_ValidatesCorrectly(
        string email, string password, string businessName, string partnerType, bool expectedValid)
    {
        var req = new RegisterPartnerRequest(email, null, password, businessName, partnerType);
        var result = await _partnerValidator.ValidateAsync(req);
        result.IsValid.Should().Be(expectedValid);
    }

    [Fact]
    public async Task RegisterTouristValidator_Language_MustBeSupported()
    {
        var req = new RegisterTouristRequest("test@test.com", "Password1", "John", null, "fr");
        var result = await _touristValidator.ValidateAsync(req);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PreferredLanguage");
    }
}
