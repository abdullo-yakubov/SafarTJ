namespace SafarTJ.Application.DTOs;

public record CreateReviewRequest(
    short RatingCleanliness,
    short RatingLocation,
    short RatingAccuracy,
    short RatingHospitality,
    string? Text
);

public record ReviewDto(
    Guid Id,
    Guid BookingId,
    Guid AuthorId,
    string? AuthorName,
    short RatingCleanliness,
    short RatingLocation,
    short RatingAccuracy,
    short RatingHospitality,
    decimal RatingOverall,
    string? Text,
    string? PartnerReply,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<string> PhotoUrls
);

public record ReplyReviewRequest(string Reply);

public record ModerateReviewRequest(string Status, string? Reason);
