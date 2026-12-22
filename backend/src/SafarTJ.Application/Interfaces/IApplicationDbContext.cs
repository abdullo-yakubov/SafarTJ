using Microsoft.EntityFrameworkCore;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<PartnerProfile> PartnerProfiles { get; }
    DbSet<Region> Regions { get; }
    DbSet<Location> Locations { get; }
    DbSet<Domain.Entities.Route> Routes { get; }
    DbSet<RoutePoint> RoutePoints { get; }
    DbSet<RouteStatusUpdate> RouteStatusUpdates { get; }
    DbSet<Property> Properties { get; }
    DbSet<PropertyPhoto> PropertyPhotos { get; }
    DbSet<Amenity> Amenities { get; }
    DbSet<PropertyAmenity> PropertyAmenities { get; }
    DbSet<PropertyAvailability> PropertyAvailabilities { get; }
    DbSet<Tour> Tours { get; }
    DbSet<TourDeparture> TourDepartures { get; }
    DbSet<TourItineraryDay> TourItineraryDays { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<BookingStatusHistory> BookingStatusHistories { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Review> Reviews { get; }
    DbSet<ReviewPhoto> ReviewPhotos { get; }
    DbSet<Favorite> Favorites { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<GbaoPermitApplication> GbaoPermitApplications { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<SupportTicket> SupportTickets { get; }
    DbSet<AppSetting> AppSettings { get; }
    DbSet<Translation> Translations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
