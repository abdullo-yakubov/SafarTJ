using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<PartnerProfile> PartnerProfiles => Set<PartnerProfile>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Domain.Entities.Route> Routes => Set<Domain.Entities.Route>();
    public DbSet<RoutePoint> RoutePoints => Set<RoutePoint>();
    public DbSet<RouteStatusUpdate> RouteStatusUpdates => Set<RouteStatusUpdate>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyPhoto> PropertyPhotos => Set<PropertyPhoto>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<PropertyAmenity> PropertyAmenities => Set<PropertyAmenity>();
    public DbSet<PropertyAvailability> PropertyAvailabilities => Set<PropertyAvailability>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<TourDeparture> TourDepartures => Set<TourDeparture>();
    public DbSet<TourItineraryDay> TourItineraryDays => Set<TourItineraryDay>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingStatusHistory> BookingStatusHistories => Set<BookingStatusHistory>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewPhoto> ReviewPhotos => Set<ReviewPhoto>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<GbaoPermitApplication> GbaoPermitApplications => Set<GbaoPermitApplication>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<AppSetting> AppSettings => Set<AppSetting>();
    public DbSet<Translation> Translations => Set<Translation>();

    private static readonly ValueConverter<Dictionary<string, string>, string> JsonDictConverter =
        new(
            d => JsonSerializer.Serialize(d, (JsonSerializerOptions?)null),
            s => JsonSerializer.Deserialize<Dictionary<string, string>>(s, (JsonSerializerOptions?)null) ?? new()
        );

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(256).IsRequired();
            e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(20);
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(512).IsRequired();
            e.Property(x => x.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName).HasColumnName("last_name").HasMaxLength(100);
            e.Property(x => x.AvatarUrl).HasColumnName("avatar_url").HasMaxLength(512);
            e.Property(x => x.CountryCode).HasColumnName("country_code").HasMaxLength(2);
            e.Property(x => x.PreferredLanguage).HasColumnName("preferred_language").HasMaxLength(5).HasDefaultValue("en");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired().HasDefaultValue("Active");
            e.Property(x => x.EmailConfirmed).HasColumnName("email_confirmed").HasDefaultValue(false);
            e.Property(x => x.PhoneConfirmed).HasColumnName("phone_confirmed").HasDefaultValue(false);
            e.Property(x => x.GoogleId).HasColumnName("google_id").HasMaxLength(128);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.GoogleId).IsUnique();
            e.HasIndex(x => x.Phone);
            e.HasQueryFilter(x => x.DeletedAt == null);
        });

        // Roles
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Code).IsUnique();
            e.HasData(
                new Role { Id = 1, Code = "Tourist", Name = "Tourist" },
                new Role { Id = 2, Code = "Partner", Name = "Partner" },
                new Role { Id = 3, Code = "Moderator", Name = "Moderator" },
                new Role { Id = 4, Code = "Admin", Name = "Admin" }
            );
        });

        // UserRoles
        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("user_roles");
            e.HasKey(x => new { x.UserId, x.RoleId });
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.RoleId).HasColumnName("role_id");
            e.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);
        });

        // PartnerProfiles
        modelBuilder.Entity<PartnerProfile>(e =>
        {
            e.ToTable("partner_profiles");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            e.Property(x => x.BusinessName).HasColumnName("business_name").HasMaxLength(200).IsRequired();
            e.Property(x => x.PartnerType).HasColumnName("partner_type").HasMaxLength(20).IsRequired();
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasMaxLength(20).HasDefaultValue("Pending");
            e.Property(x => x.VerificationDocumentUrl).HasColumnName("verification_document_url").HasMaxLength(512);
            e.Property(x => x.PayoutDetails).HasColumnName("payout_details").HasColumnType("jsonb");
            e.Property(x => x.RatingAvg).HasColumnName("rating_avg").HasPrecision(2, 1).HasDefaultValue(0m);
            e.Property(x => x.ReviewsCount).HasColumnName("reviews_count").HasDefaultValue(0);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithOne(x => x.PartnerProfile).HasForeignKey<PartnerProfile>(x => x.UserId);
        });

        // Regions
        modelBuilder.Entity<Region>(e =>
        {
            e.ToTable("regions");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.NameEn).HasColumnName("name_en").HasMaxLength(100).IsRequired();
            e.Property(x => x.NameRu).HasColumnName("name_ru").HasMaxLength(100).IsRequired();
            e.Property(x => x.NameTj).HasColumnName("name_tj").HasMaxLength(100).IsRequired();
            e.HasData(
                new Region { Id = 1, NameEn = "Dushanbe", NameRu = "Душанбе", NameTj = "Душанбе" },
                new Region { Id = 2, NameEn = "GBAO", NameRu = "ГБАО", NameTj = "ҒБАО" },
                new Region { Id = 3, NameEn = "Sughd", NameRu = "Согд", NameTj = "Суғд" },
                new Region { Id = 4, NameEn = "Khatlon", NameRu = "Хатлон", NameTj = "Хатлон" },
                new Region { Id = 5, NameEn = "RRS", NameRu = "РРП", NameTj = "РРП" }
            );
        });

        // Locations
        modelBuilder.Entity<Location>(e =>
        {
            e.ToTable("locations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.RegionId).HasColumnName("region_id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            e.Property(x => x.Type).HasColumnName("type").HasMaxLength(30).IsRequired();
            e.Property(x => x.Geom).HasColumnName("geom").HasColumnType("geography(Point,4326)").IsRequired();
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.PhotoUrl).HasColumnName("photo_url").HasMaxLength(512);
            e.Property(x => x.Verified).HasColumnName("verified").HasDefaultValue(false);
            e.Property(x => x.CreatedBy).HasColumnName("created_by");
            e.HasOne(x => x.Region).WithMany(x => x.Locations).HasForeignKey(x => x.RegionId);
            e.HasOne(x => x.Creator).WithMany().HasForeignKey(x => x.CreatedBy);
        });

        // Routes
        modelBuilder.Entity<Domain.Entities.Route>(e =>
        {
            e.ToTable("routes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            e.Property(x => x.Description).HasColumnName("description");
            e.Property(x => x.Difficulty).HasColumnName("difficulty").HasMaxLength(20);
            e.Property(x => x.EstimatedDays).HasColumnName("estimated_days");
            e.Property(x => x.RegionId).HasColumnName("region_id");
            e.Property(x => x.CoverPhotoUrl).HasColumnName("cover_photo_url").HasMaxLength(512);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Open");
            e.HasOne(x => x.Region).WithMany(x => x.Routes).HasForeignKey(x => x.RegionId);
        });

        // RoutePoints
        modelBuilder.Entity<RoutePoint>(e =>
        {
            e.ToTable("route_points");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.RouteId).HasColumnName("route_id");
            e.Property(x => x.LocationId).HasColumnName("location_id");
            e.Property(x => x.SequenceOrder).HasColumnName("sequence_order");
            e.Property(x => x.Geom).HasColumnName("geom").HasColumnType("geography(Point,4326)");
            e.Property(x => x.Notes).HasColumnName("notes");
            e.HasOne(x => x.Route).WithMany(x => x.RoutePoints).HasForeignKey(x => x.RouteId);
            e.HasOne(x => x.Location).WithMany(x => x.RoutePoints).HasForeignKey(x => x.LocationId);
        });

        // RouteStatusUpdates
        modelBuilder.Entity<RouteStatusUpdate>(e =>
        {
            e.ToTable("route_status_updates");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.RouteId).HasColumnName("route_id");
            e.Property(x => x.ReportedBy).HasColumnName("reported_by");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20);
            e.Property(x => x.Comment).HasColumnName("comment");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.Route).WithMany(x => x.StatusUpdates).HasForeignKey(x => x.RouteId);
            e.HasOne(x => x.Reporter).WithMany().HasForeignKey(x => x.ReportedBy);
        });

        // Properties
        modelBuilder.Entity<Property>(e =>
        {
            e.ToTable("properties");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.PartnerId).HasColumnName("partner_id").IsRequired();
            e.Property(x => x.Type).HasColumnName("type").HasMaxLength(20).IsRequired();
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("jsonb").IsRequired()
                .HasConversion(JsonDictConverter);
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("jsonb").IsRequired()
                .HasConversion(JsonDictConverter);
            e.Property(x => x.RegionId).HasColumnName("region_id");
            e.Property(x => x.Geom).HasColumnName("geom").HasColumnType("geography(Point,4326)").IsRequired();
            e.Property(x => x.AddressText).HasColumnName("address_text").HasMaxLength(300);
            e.Property(x => x.PricePerNight).HasColumnName("price_per_night").HasPrecision(10, 2).IsRequired();
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).HasDefaultValue("TJS");
            e.Property(x => x.Capacity).HasColumnName("capacity").IsRequired();
            e.Property(x => x.MinNights).HasColumnName("min_nights").HasDefaultValue((short)1);
            e.Property(x => x.CancellationPolicy).HasColumnName("cancellation_policy").HasMaxLength(20).HasDefaultValue("Moderate");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Draft");
            e.Property(x => x.RatingAvg).HasColumnName("rating_avg").HasPrecision(2, 1).HasDefaultValue(0m);
            e.Property(x => x.ReviewsCount).HasColumnName("reviews_count").HasDefaultValue(0);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.Property(x => x.DeletedAt).HasColumnName("deleted_at");
            e.HasOne(x => x.Partner).WithMany(x => x.Properties).HasForeignKey(x => x.PartnerId);
            e.HasOne(x => x.Region).WithMany(x => x.Properties).HasForeignKey(x => x.RegionId);
            e.HasIndex(x => new { x.RegionId, x.Status });
            e.HasQueryFilter(x => x.DeletedAt == null);
        });

        // PropertyPhotos
        modelBuilder.Entity<PropertyPhoto>(e =>
        {
            e.ToTable("property_photos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.PropertyId).HasColumnName("property_id");
            e.Property(x => x.Url).HasColumnName("url").HasMaxLength(512).IsRequired();
            e.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue((short)0);
            e.Property(x => x.IsCover).HasColumnName("is_cover").HasDefaultValue(false);
            e.HasOne(x => x.Property).WithMany(x => x.Photos).HasForeignKey(x => x.PropertyId);
        });

        // Amenities
        modelBuilder.Entity<Amenity>(e =>
        {
            e.ToTable("amenities");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            e.Property(x => x.Icon).HasColumnName("icon").HasMaxLength(50);
            e.Property(x => x.NameRu).HasColumnName("name_ru").HasMaxLength(100);
            e.Property(x => x.NameEn).HasColumnName("name_en").HasMaxLength(100);
            e.Property(x => x.NameTj).HasColumnName("name_tj").HasMaxLength(100);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasData(
                new Amenity { Id = 1, Code = "wifi", Icon = "wifi", NameRu = "Wi-Fi", NameEn = "Wi-Fi", NameTj = "Wi-Fi" },
                new Amenity { Id = 2, Code = "hot_water", Icon = "droplets", NameRu = "Горячая вода", NameEn = "Hot water", NameTj = "Оби гарм" },
                new Amenity { Id = 3, Code = "parking", Icon = "car", NameRu = "Парковка", NameEn = "Parking", NameTj = "Паркинг" },
                new Amenity { Id = 4, Code = "meals", Icon = "utensils", NameRu = "Питание включено", NameEn = "Meals included", NameTj = "Хӯрок дохил" },
                new Amenity { Id = 5, Code = "heating", Icon = "flame", NameRu = "Отопление", NameEn = "Heating", NameTj = "Гармкунӣ" }
            );
        });

        // PropertyAmenities
        modelBuilder.Entity<PropertyAmenity>(e =>
        {
            e.ToTable("property_amenities");
            e.HasKey(x => new { x.PropertyId, x.AmenityId });
            e.Property(x => x.PropertyId).HasColumnName("property_id");
            e.Property(x => x.AmenityId).HasColumnName("amenity_id");
            e.HasOne(x => x.Property).WithMany(x => x.PropertyAmenities).HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.Amenity).WithMany(x => x.PropertyAmenities).HasForeignKey(x => x.AmenityId);
        });

        // PropertyAvailability
        modelBuilder.Entity<PropertyAvailability>(e =>
        {
            e.ToTable("property_availability");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.PropertyId).HasColumnName("property_id");
            e.Property(x => x.Date).HasColumnName("date");
            e.Property(x => x.IsAvailable).HasColumnName("is_available").HasDefaultValue(true);
            e.HasIndex(x => new { x.PropertyId, x.Date }).IsUnique();
            e.HasOne(x => x.Property).WithMany(x => x.Availabilities).HasForeignKey(x => x.PropertyId);
        });

        // Tours
        modelBuilder.Entity<Tour>(e =>
        {
            e.ToTable("tours");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.PartnerId).HasColumnName("partner_id");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("jsonb").IsRequired()
                .HasConversion(JsonDictConverter);
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("jsonb").IsRequired()
                .HasConversion(JsonDictConverter);
            e.Property(x => x.RouteId).HasColumnName("route_id");
            e.Property(x => x.DurationDays).HasColumnName("duration_days").IsRequired();
            e.Property(x => x.PricePerPerson).HasColumnName("price_per_person").HasPrecision(10, 2).IsRequired();
            e.Property(x => x.MinGroupSize).HasColumnName("min_group_size").HasDefaultValue((short)1);
            e.Property(x => x.MaxGroupSize).HasColumnName("max_group_size").IsRequired();
            e.Property(x => x.Includes).HasColumnName("includes");
            e.Property(x => x.Excludes).HasColumnName("excludes");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Draft");
            e.Property(x => x.RatingAvg).HasColumnName("rating_avg").HasPrecision(2, 1).HasDefaultValue(0m);
            e.HasOne(x => x.Partner).WithMany(x => x.Tours).HasForeignKey(x => x.PartnerId);
            e.HasOne(x => x.Route).WithMany(x => x.Tours).HasForeignKey(x => x.RouteId);
        });

        // TourDepartures
        modelBuilder.Entity<TourDeparture>(e =>
        {
            e.ToTable("tour_departures");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.TourId).HasColumnName("tour_id");
            e.Property(x => x.StartDate).HasColumnName("start_date");
            e.Property(x => x.SeatsTotal).HasColumnName("seats_total");
            e.Property(x => x.SeatsBooked).HasColumnName("seats_booked").HasDefaultValue((short)0);
            e.HasOne(x => x.Tour).WithMany(x => x.Departures).HasForeignKey(x => x.TourId);
        });

        // TourItineraryDays
        modelBuilder.Entity<TourItineraryDay>(e =>
        {
            e.ToTable("tour_itinerary_days");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.TourId).HasColumnName("tour_id");
            e.Property(x => x.DayNumber).HasColumnName("day_number");
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(200);
            e.Property(x => x.Description).HasColumnName("description");
            e.HasOne(x => x.Tour).WithMany(x => x.ItineraryDays).HasForeignKey(x => x.TourId);
        });

        // Bookings
        modelBuilder.Entity<Booking>(e =>
        {
            e.ToTable("bookings");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.BookingType).HasColumnName("booking_type").HasMaxLength(20).IsRequired();
            e.Property(x => x.PropertyId).HasColumnName("property_id");
            e.Property(x => x.TourDepartureId).HasColumnName("tour_departure_id");
            e.Property(x => x.TouristId).HasColumnName("tourist_id").IsRequired();
            e.Property(x => x.CheckIn).HasColumnName("check_in");
            e.Property(x => x.CheckOut).HasColumnName("check_out");
            e.Property(x => x.GuestsCount).HasColumnName("guests_count").IsRequired();
            e.Property(x => x.TotalPrice).HasColumnName("total_price").HasPrecision(10, 2).IsRequired();
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).HasDefaultValue("TJS");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired().HasDefaultValue("Pending");
            e.Property(x => x.HoldExpiresAt).HasColumnName("hold_expires_at");
            e.Property(x => x.GuestComment).HasColumnName("guest_comment").HasMaxLength(500);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.Property).WithMany(x => x.Bookings).HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.TourDeparture).WithMany(x => x.Bookings).HasForeignKey(x => x.TourDepartureId);
            e.HasOne(x => x.Tourist).WithMany(x => x.Bookings).HasForeignKey(x => x.TouristId);
        });

        // BookingStatusHistory
        modelBuilder.Entity<BookingStatusHistory>(e =>
        {
            e.ToTable("booking_status_history");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.BookingId).HasColumnName("booking_id");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20);
            e.Property(x => x.ChangedBy).HasColumnName("changed_by");
            e.Property(x => x.ChangedAt).HasColumnName("changed_at").HasDefaultValueSql("now()");
            e.Property(x => x.Comment).HasColumnName("comment").HasMaxLength(300);
            e.HasOne(x => x.Booking).WithMany(x => x.StatusHistory).HasForeignKey(x => x.BookingId);
            e.HasOne(x => x.Changer).WithMany().HasForeignKey(x => x.ChangedBy);
        });

        // Payments
        modelBuilder.Entity<Payment>(e =>
        {
            e.ToTable("payments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.BookingId).HasColumnName("booking_id").IsRequired();
            e.Property(x => x.Provider).HasColumnName("provider").HasMaxLength(20).IsRequired();
            e.Property(x => x.ProviderTransactionId).HasColumnName("provider_transaction_id").HasMaxLength(128);
            e.Property(x => x.Amount).HasColumnName("amount").HasPrecision(10, 2).IsRequired();
            e.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
            e.Property(x => x.CommissionAmount).HasColumnName("commission_amount").HasPrecision(10, 2).IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.Property(x => x.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(64);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(x => x.IdempotencyKey).IsUnique();
            e.HasOne(x => x.Booking).WithMany(x => x.Payments).HasForeignKey(x => x.BookingId);
        });

        // Reviews
        modelBuilder.Entity<Review>(e =>
        {
            e.ToTable("reviews");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.BookingId).HasColumnName("booking_id").IsRequired();
            e.Property(x => x.AuthorId).HasColumnName("author_id");
            e.Property(x => x.RatingCleanliness).HasColumnName("rating_cleanliness");
            e.Property(x => x.RatingLocation).HasColumnName("rating_location");
            e.Property(x => x.RatingAccuracy).HasColumnName("rating_accuracy");
            e.Property(x => x.RatingHospitality).HasColumnName("rating_hospitality");
            e.Property(x => x.RatingOverall).HasColumnName("rating_overall").HasPrecision(2, 1);
            e.Property(x => x.Text).HasColumnName("text");
            e.Property(x => x.PartnerReply).HasColumnName("partner_reply");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("PendingModeration");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(x => x.BookingId).IsUnique();
            e.HasOne(x => x.Booking).WithOne(x => x.Review).HasForeignKey<Review>(x => x.BookingId);
            e.HasOne(x => x.Author).WithMany(x => x.Reviews).HasForeignKey(x => x.AuthorId);
        });

        // ReviewPhotos
        modelBuilder.Entity<ReviewPhoto>(e =>
        {
            e.ToTable("review_photos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.ReviewId).HasColumnName("review_id");
            e.Property(x => x.Url).HasColumnName("url").HasMaxLength(512);
            e.HasOne(x => x.Review).WithMany(x => x.Photos).HasForeignKey(x => x.ReviewId);
        });

        // Favorites
        modelBuilder.Entity<Favorite>(e =>
        {
            e.ToTable("favorites");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.PropertyId).HasColumnName("property_id");
            e.Property(x => x.TourId).HasColumnName("tour_id");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasIndex(x => new { x.UserId, x.PropertyId, x.TourId }).IsUnique();
            e.HasOne(x => x.User).WithMany(x => x.Favorites).HasForeignKey(x => x.UserId);
            e.HasOne(x => x.Property).WithMany(x => x.Favorites).HasForeignKey(x => x.PropertyId);
            e.HasOne(x => x.Tour).WithMany(x => x.Favorites).HasForeignKey(x => x.TourId);
        });

        // Notifications
        modelBuilder.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.Type).HasColumnName("type").HasMaxLength(40);
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(200);
            e.Property(x => x.Body).HasColumnName("body");
            e.Property(x => x.IsRead).HasColumnName("is_read").HasDefaultValue(false);
            e.Property(x => x.Channel).HasColumnName("channel").HasMaxLength(10);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany(x => x.Notifications).HasForeignKey(x => x.UserId);
        });

        // GbaoPermitApplications
        modelBuilder.Entity<GbaoPermitApplication>(e =>
        {
            e.ToTable("gbao_permit_applications");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.TouristId).HasColumnName("tourist_id");
            e.Property(x => x.PassportNumber).HasColumnName("passport_number").HasMaxLength(50).IsRequired();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(200).IsRequired();
            e.Property(x => x.Nationality).HasColumnName("nationality").HasMaxLength(100).IsRequired();
            e.Property(x => x.TripStartDate).HasColumnName("trip_start_date").IsRequired();
            e.Property(x => x.TripEndDate).HasColumnName("trip_end_date").IsRequired();
            e.Property(x => x.RouteDescription).HasColumnName("route_description");
            e.Property(x => x.PassportScanUrl).HasColumnName("passport_scan_url").HasMaxLength(512).IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Submitted");
            e.Property(x => x.OperatorComment).HasColumnName("operator_comment");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.Tourist).WithMany().HasForeignKey(x => x.TouristId);
        });

        // RefreshTokens
        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.TokenHash).HasColumnName("token_hash").HasMaxLength(512);
            e.Property(x => x.ExpiresAt).HasColumnName("expires_at");
            e.Property(x => x.RevokedAt).HasColumnName("revoked_at");
            e.Property(x => x.CreatedByIp).HasColumnName("created_by_ip").HasMaxLength(45);
            e.HasOne(x => x.User).WithMany(x => x.RefreshTokens).HasForeignKey(x => x.UserId);
        });

        // AuditLogs
        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("audit_log");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.Action).HasColumnName("action").HasMaxLength(100);
            e.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(50);
            e.Property(x => x.EntityId).HasColumnName("entity_id");
            e.Property(x => x.Payload).HasColumnName("payload").HasColumnType("jsonb");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });

        // SupportTickets
        modelBuilder.Entity<SupportTicket>(e =>
        {
            e.ToTable("support_tickets");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.UserId).HasColumnName("user_id");
            e.Property(x => x.Subject).HasColumnName("subject").HasMaxLength(200);
            e.Property(x => x.Message).HasColumnName("message");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Open");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        });

        // AppSettings
        modelBuilder.Entity<AppSetting>(e =>
        {
            e.ToTable("app_settings");
            e.HasKey(x => x.Key);
            e.Property(x => x.Key).HasColumnName("key").HasMaxLength(100);
            e.Property(x => x.Value).HasColumnName("value").HasColumnType("jsonb");
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(300);
            e.HasData(
                new AppSetting { Key = "commission_rate", Value = "0.12", Description = "Platform commission rate" },
                new AppSetting { Key = "soft_hold_minutes", Value = "15", Description = "Soft hold duration in minutes" },
                new AppSetting { Key = "supported_languages", Value = "[\"en\",\"ru\",\"tj\"]", Description = "Supported interface languages" }
            );
        });

        // Translations
        modelBuilder.Entity<Translation>(e =>
        {
            e.ToTable("translations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").HasDefaultValueSql("gen_random_uuid()");
            e.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(30);
            e.Property(x => x.EntityId).HasColumnName("entity_id");
            e.Property(x => x.Lang).HasColumnName("lang").HasMaxLength(5);
            e.Property(x => x.Field).HasColumnName("field").HasMaxLength(50);
            e.Property(x => x.Value).HasColumnName("value");
            e.Property(x => x.IsMachineTranslated).HasColumnName("is_machine_translated").HasDefaultValue(false);
        });
    }
}
