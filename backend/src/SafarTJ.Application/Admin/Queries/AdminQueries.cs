using MediatR;
using Microsoft.EntityFrameworkCore;
using SafarTJ.Application.DTOs;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Application.Admin.Queries;

// ──────────────────────────────────────────────────────────────────────
// Users
// ──────────────────────────────────────────────────────────────────────

public record AdminUserDto(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    string? AvatarUrl,
    string Status,
    IReadOnlyList<string> Roles,
    DateTimeOffset CreatedAt
);

public record GetAdminUsersQuery(
    string? Search,
    string? Role,
    string? Status,
    int Page,
    int PageSize
) : IRequest<PagedResult<AdminUserDto>>;

public class GetAdminUsersQueryHandler : IRequestHandler<GetAdminUsersQuery, PagedResult<AdminUserDto>>
{
    private readonly IApplicationDbContext _db;

    public GetAdminUsersQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<AdminUserDto>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Users
            .AsNoTracking()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(s) ||
                (u.FirstName != null && u.FirstName.ToLower().Contains(s)) ||
                (u.LastName != null && u.LastName.ToLower().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(request.Role))
            query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Code == request.Role));

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(u => u.Status == request.Status);

        var total = await query.CountAsync(cancellationToken);
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new AdminUserDto(
                u.Id,
                u.Email,
                u.FirstName,
                u.LastName,
                u.AvatarUrl,
                u.Status,
                u.UserRoles.Select(ur => ur.Role.Code).ToList(),
                u.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminUserDto>(users, total, request.Page, request.PageSize);
    }
}

// ──────────────────────────────────────────────────────────────────────
// Admin update user status
// ──────────────────────────────────────────────────────────────────────

public record AdminUpdateUserStatusCommand(Guid UserId, string Status) : IRequest;

public class AdminUpdateUserStatusCommandHandler : IRequestHandler<AdminUpdateUserStatusCommand>
{
    private readonly IApplicationDbContext _db;

    public AdminUpdateUserStatusCommandHandler(IApplicationDbContext db) => _db = db;

    public async Task Handle(AdminUpdateUserStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await _db.Users.FindAsync([request.UserId], cancellationToken)
            ?? throw new SafarTJ.Domain.Exceptions.NotFoundException("User", request.UserId);

        user.Status = request.Status;
        await _db.SaveChangesAsync(cancellationToken);
    }
}

// ──────────────────────────────────────────────────────────────────────
// Bookings
// ──────────────────────────────────────────────────────────────────────

public record GetAdminBookingsQuery(
    string? Status,
    int Page,
    int PageSize
) : IRequest<PagedResult<BookingDto>>;

public class GetAdminBookingsQueryHandler : IRequestHandler<GetAdminBookingsQuery, PagedResult<BookingDto>>
{
    private readonly IApplicationDbContext _db;

    public GetAdminBookingsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<PagedResult<BookingDto>> Handle(GetAdminBookingsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Bookings.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(b => b.Status == request.Status);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(b => new BookingDto(
                b.Id,
                b.BookingType,
                b.PropertyId,
                b.TourDepartureId,
                b.TouristId,
                b.CheckIn,
                b.CheckOut,
                b.GuestsCount,
                b.TotalPrice,
                b.Currency ?? "TJS",
                b.Status,
                b.HoldExpiresAt,
                b.GuestComment,
                b.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<BookingDto>(items, total, request.Page, request.PageSize);
    }
}

// ──────────────────────────────────────────────────────────────────────
// Dashboard Stats
// ──────────────────────────────────────────────────────────────────────

public record AdminStatsDto(
    int TotalUsers,
    int TotalProperties,
    int TotalBookings,
    int ActiveBookings,
    decimal TotalRevenue
);

public record GetAdminStatsQuery : IRequest<AdminStatsDto>;

public class GetAdminStatsQueryHandler : IRequestHandler<GetAdminStatsQuery, AdminStatsDto>
{
    private readonly IApplicationDbContext _db;

    public GetAdminStatsQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<AdminStatsDto> Handle(GetAdminStatsQuery request, CancellationToken cancellationToken)
    {
        var totalUsers = await _db.Users.CountAsync(cancellationToken);
        var totalProperties = await _db.Properties.CountAsync(cancellationToken);
        var totalBookings = await _db.Bookings.CountAsync(cancellationToken);
        var activeBookings = await _db.Bookings
            .CountAsync(b => b.Status == "Confirmed" || b.Status == "Pending", cancellationToken);
        var totalRevenue = await _db.Bookings
            .Where(b => b.Status == "Completed")
            .SumAsync(b => b.TotalPrice, cancellationToken);

        return new AdminStatsDto(totalUsers, totalProperties, totalBookings, activeBookings, totalRevenue);
    }
}
