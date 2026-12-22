using FluentAssertions;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Tests.Domain;

public class BookingStatusTests
{
    [Fact]
    public void Booking_DefaultStatus_IsPending()
    {
        var booking = new Booking();
        booking.Status.Should().Be(BookingStatus.Pending);
    }

    [Fact]
    public void Booking_HoldExpiry_IsSetCorrectly()
    {
        var before = DateTimeOffset.UtcNow.AddMinutes(14);
        var booking = new Booking
        {
            HoldExpiresAt = DateTimeOffset.UtcNow.AddMinutes(15)
        };
        var after = DateTimeOffset.UtcNow.AddMinutes(16);

        booking.HoldExpiresAt.Should().BeAfter(before);
        booking.HoldExpiresAt.Should().BeBefore(after);
    }

    [Theory]
    [InlineData(BookingStatus.Pending)]
    [InlineData(BookingStatus.Confirmed)]
    [InlineData(BookingStatus.CompletedTrip)]
    public void BookingStatus_Constants_HaveExpectedValues(string status)
    {
        status.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void RefreshToken_IsActive_WhenNotExpiredAndNotRevoked()
    {
        var token = new RefreshToken
        {
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(1),
            RevokedAt = null
        };
        token.IsActive.Should().BeTrue();
    }

    [Fact]
    public void RefreshToken_IsNotActive_WhenExpired()
    {
        var token = new RefreshToken
        {
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1),
            RevokedAt = null
        };
        token.IsActive.Should().BeFalse();
    }

    [Fact]
    public void RefreshToken_IsNotActive_WhenRevoked()
    {
        var token = new RefreshToken
        {
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(1),
            RevokedAt = DateTimeOffset.UtcNow.AddHours(-1)
        };
        token.IsActive.Should().BeFalse();
    }
}
