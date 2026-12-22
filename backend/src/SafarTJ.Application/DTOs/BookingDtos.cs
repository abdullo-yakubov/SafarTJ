namespace SafarTJ.Application.DTOs;

public record CreateBookingRequest(
    string BookingType,
    Guid? PropertyId,
    Guid? TourDepartureId,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    short GuestsCount,
    string? GuestComment
);

public record BookingDto(
    Guid Id,
    string BookingType,
    Guid? PropertyId,
    Guid? TourDepartureId,
    Guid TouristId,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    short GuestsCount,
    decimal TotalPrice,
    string Currency,
    string Status,
    DateTimeOffset? HoldExpiresAt,
    string? GuestComment,
    DateTimeOffset CreatedAt
);

public record CancelBookingRequest(string? Reason);

public record BookingFilterQuery(
    string? Status,
    int Page = 1,
    int PageSize = 20
);
