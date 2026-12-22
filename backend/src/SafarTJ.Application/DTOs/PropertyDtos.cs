namespace SafarTJ.Application.DTOs;

public record PropertyListItemDto(
    Guid Id,
    MultilingualText Title,
    string Type,
    string? RegionName,
    GeoPoint? Location,
    decimal PricePerNight,
    string Currency,
    short Capacity,
    decimal RatingAvg,
    int ReviewsCount,
    string Status,
    string? CoverPhotoUrl,
    string CancellationPolicy
);

public record PropertyDetailDto(
    Guid Id,
    Guid PartnerId,
    MultilingualText Title,
    MultilingualText Description,
    string Type,
    short? RegionId,
    string? RegionName,
    GeoPoint? Location,
    string? AddressText,
    decimal PricePerNight,
    string Currency,
    short Capacity,
    short MinNights,
    string CancellationPolicy,
    string Status,
    decimal RatingAvg,
    int ReviewsCount,
    IReadOnlyList<PropertyPhotoDto> Photos,
    IReadOnlyList<AmenityDto> Amenities,
    DateTimeOffset CreatedAt
);

public record PropertyPhotoDto(Guid Id, string Url, short SortOrder, bool IsCover);

public record AmenityDto(short Id, string Code, string? Icon, string? NameEn, string? NameRu, string? NameTj);

public record CreatePropertyRequest(
    string Type,
    MultilingualText Title,
    MultilingualText Description,
    short? RegionId,
    double Lat,
    double Lng,
    string? AddressText,
    decimal PricePerNight,
    string Currency,
    short Capacity,
    short MinNights,
    string CancellationPolicy,
    IList<short>? AmenityIds
);

public record UpdatePropertyRequest(
    string? Type,
    MultilingualText? Title,
    MultilingualText? Description,
    short? RegionId,
    double? Lat,
    double? Lng,
    string? AddressText,
    decimal? PricePerNight,
    string? Currency,
    short? Capacity,
    short? MinNights,
    string? CancellationPolicy,
    IList<short>? AmenityIds
);

public record AvailabilityUpdateItem(DateOnly Date, bool IsAvailable);

public record UpdateAvailabilityRequest(IList<AvailabilityUpdateItem> Dates);

public record PropertySearchQuery(
    string? Q,
    double? Lat,
    double? Lng,
    double? RadiusKm,
    short? Region,
    decimal? PriceMin,
    decimal? PriceMax,
    string? Type,
    string? Amenities,
    DateOnly? CheckIn,
    DateOnly? CheckOut,
    int? Guests,
    string? Sort,
    int Page = 1,
    int PageSize = 20
);
