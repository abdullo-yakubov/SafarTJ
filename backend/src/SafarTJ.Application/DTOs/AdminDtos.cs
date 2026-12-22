namespace SafarTJ.Application.DTOs;

public record DashboardSummaryDto(
    int BookingsLast30Days,
    decimal RevenueLast30Days,
    int NewPartnersLast30Days,
    int ActiveListings
);

public record AdminUserListItemDto(
    Guid Id,
    string Email,
    string FirstName,
    string? LastName,
    IReadOnlyList<string> Roles,
    string Status,
    DateTimeOffset CreatedAt
);

public record UpdateUserStatusRequest(string Status);

public record ModeratePropertyRequest(string Status, string? Reason);

public record AdminSettingDto(string Key, string Value, string? Description);

public record UpdateSettingRequest(string Value);

public record AuditLogDto(
    Guid Id,
    Guid? UserId,
    string? UserEmail,
    string Action,
    string EntityType,
    Guid? EntityId,
    DateTimeOffset CreatedAt
);
