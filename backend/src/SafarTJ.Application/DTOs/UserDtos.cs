namespace SafarTJ.Application.DTOs;

public record UserProfileDto(
    Guid Id,
    string Email,
    string? Phone,
    string FirstName,
    string? LastName,
    string? AvatarUrl,
    string? CountryCode,
    string PreferredLanguage,
    string Status,
    bool EmailConfirmed,
    bool PhoneConfirmed,
    IReadOnlyList<string> Roles,
    DateTimeOffset CreatedAt
);

public record UpdateProfileRequest(
    string? FirstName,
    string? LastName,
    string? AvatarUrl,
    string? PreferredLanguage,
    string? CountryCode
);

public record PartnerProfileDto(
    Guid Id,
    Guid UserId,
    string BusinessName,
    string PartnerType,
    string? Description,
    string VerificationStatus,
    decimal RatingAvg,
    int ReviewsCount,
    DateTimeOffset CreatedAt
);

public record UpdatePartnerProfileRequest(
    string? BusinessName,
    string? Description,
    string? PartnerType
);

public record AddFavoriteRequest(Guid? PropertyId, Guid? TourId);

public record FavoriteDto(
    Guid Id,
    Guid? PropertyId,
    Guid? TourId,
    DateTimeOffset CreatedAt
);
