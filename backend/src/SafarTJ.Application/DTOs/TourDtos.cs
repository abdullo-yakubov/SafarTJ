namespace SafarTJ.Application.DTOs;

public record TourListItemDto(
    Guid Id,
    MultilingualText Title,
    short DurationDays,
    decimal PricePerPerson,
    string Status,
    decimal RatingAvg,
    short MinGroupSize,
    short MaxGroupSize
);

public record TourDetailDto(
    Guid Id,
    Guid PartnerId,
    MultilingualText Title,
    MultilingualText Description,
    Guid? RouteId,
    short DurationDays,
    decimal PricePerPerson,
    short MinGroupSize,
    short MaxGroupSize,
    string? Includes,
    string? Excludes,
    string Status,
    decimal RatingAvg,
    IReadOnlyList<TourDepartureDto> Departures,
    IReadOnlyList<TourItineraryDayDto> ItineraryDays
);

public record TourDepartureDto(Guid Id, DateOnly StartDate, short SeatsTotal, short SeatsBooked, short SeatsAvailable);

public record TourItineraryDayDto(Guid Id, short DayNumber, string Title, string? Description);

public record CreateTourRequest(
    MultilingualText Title,
    MultilingualText Description,
    Guid? RouteId,
    short DurationDays,
    decimal PricePerPerson,
    short MinGroupSize,
    short MaxGroupSize,
    string? Includes,
    string? Excludes
);

public record UpdateTourRequest(
    MultilingualText? Title,
    MultilingualText? Description,
    Guid? RouteId,
    short? DurationDays,
    decimal? PricePerPerson,
    short? MinGroupSize,
    short? MaxGroupSize,
    string? Includes,
    string? Excludes
);

public record AddDepartureRequest(DateOnly StartDate, short SeatsTotal);
