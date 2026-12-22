namespace SafarTJ.Application.DTOs;

public record CreateGbaoApplicationRequest(
    string FullName,
    string PassportNumber,
    string Nationality,
    DateOnly TripStartDate,
    DateOnly TripEndDate,
    string? RouteDescription
);

public record GbaoApplicationDto(
    Guid Id,
    Guid TouristId,
    string FullName,
    string Nationality,
    DateOnly TripStartDate,
    DateOnly TripEndDate,
    string? RouteDescription,
    string PassportScanUrl,
    string Status,
    string? OperatorComment,
    DateTimeOffset CreatedAt
);

public record ModerateGbaoRequest(string Status, string? OperatorComment);
