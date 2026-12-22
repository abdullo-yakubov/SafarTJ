using FluentAssertions;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Validators;

namespace SafarTJ.Tests.Validators;

public class PropertyValidatorTests
{
    private readonly CreatePropertyValidator _validator = new();

    private static CreatePropertyRequest ValidRequest(
        string type = "GuestHouse",
        decimal price = 150,
        short capacity = 4,
        short minNights = 1,
        string policy = "Moderate") =>
        new(
            Type: type,
            Title: new MultilingualText("Гостевой дом", "Guesthouse", null),
            Description: new MultilingualText("Описание", "Description", null),
            RegionId: 1,
            Lat: 37.49,
            Lng: 71.53,
            AddressText: "ул. Ленина, Хорог",
            PricePerNight: price,
            Currency: "TJS",
            Capacity: capacity,
            MinNights: minNights,
            CancellationPolicy: policy,
            AmenityIds: new List<short> { 1, 2 }
        );

    [Fact]
    public async Task ValidRequest_Passes()
    {
        var result = await _validator.ValidateAsync(ValidRequest());
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("InvalidType")]
    [InlineData("")]
    [InlineData("guesthouse")]
    public async Task InvalidType_Fails(string type)
    {
        var result = await _validator.ValidateAsync(ValidRequest(type: type));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Type");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public async Task ZeroOrNegativePrice_Fails(decimal price)
    {
        var result = await _validator.ValidateAsync(ValidRequest(price: price));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PricePerNight");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ZeroOrNegativeCapacity_Fails(short capacity)
    {
        var result = await _validator.ValidateAsync(ValidRequest(capacity: capacity));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Capacity");
    }

    [Theory]
    [InlineData("Flexible")]
    [InlineData("Moderate")]
    [InlineData("Strict")]
    public async Task AllValidPolicies_Pass(string policy)
    {
        var result = await _validator.ValidateAsync(ValidRequest(policy: policy));
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task InvalidPolicy_Fails()
    {
        var result = await _validator.ValidateAsync(ValidRequest(policy: "Unknown"));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CancellationPolicy");
    }
}
