namespace SafarTJ.Application.DTOs;

public record RouteListItemDto(Guid Id, string Name, string? Difficulty, short? EstimatedDays, string Status, string? CoverPhotoUrl);

public record RouteDetailDto(
    Guid Id,
    string Name,
    string? Description,
    string? Difficulty,
    short? EstimatedDays,
    short? RegionId,
    string Status,
    string? CoverPhotoUrl,
    IReadOnlyList<RoutePointDto> Points,
    IReadOnlyList<RouteStatusUpdateDto> StatusUpdates
);

public record RoutePointDto(Guid Id, short SequenceOrder, GeoPoint? Geom, Guid? LocationId, string? Notes);

public record RouteStatusUpdateDto(Guid Id, string Status, string? Comment, DateTimeOffset CreatedAt);

public record AddRouteStatusRequest(string Status, string? Comment);

public record OfflinePackageDto(string PackageUrl, IReadOnlyList<LocationDto> Locations);

public record LocationDto(
    Guid Id,
    string Name,
    string Type,
    GeoPoint Geom,
    string? Description,
    string? PhotoUrl,
    bool Verified,
    short? RegionId
);
