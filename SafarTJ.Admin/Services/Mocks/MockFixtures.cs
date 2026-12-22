using SafarTJ.Admin.Models.AuditLog;
using SafarTJ.Admin.Models.Bookings;
using SafarTJ.Admin.Models.Gbao;
using SafarTJ.Admin.Models.Payments;
using SafarTJ.Admin.Models.Properties;
using SafarTJ.Admin.Models.Reviews;
using SafarTJ.Admin.Models.Routes;
using SafarTJ.Admin.Models.Settings;
using SafarTJ.Admin.Models.Tours;
using SafarTJ.Admin.Models.Users;

namespace SafarTJ.Admin.Services.Mocks;

public static class MockFixtures
{
    public static readonly List<UserDto> Users =
    [
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Email = "tourist1@example.com", FirstName = "Иван", LastName = "Петров", Status = "Active", Roles = ["Tourist"], CountryCode = "RU", CreatedAt = DateTime.UtcNow.AddDays(-90), EmailConfirmed = true },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Email = "tourist2@example.com", FirstName = "Emma", LastName = "Johnson", Status = "Active", Roles = ["Tourist"], CountryCode = "US", CreatedAt = DateTime.UtcNow.AddDays(-60), EmailConfirmed = true },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Email = "partner1@example.com", FirstName = "Бахром", LastName = "Холиков", Status = "Active", Roles = ["Partner"], CountryCode = "TJ", CreatedAt = DateTime.UtcNow.AddDays(-120), EmailConfirmed = true, PhoneConfirmed = true },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000004"), Email = "partner2@example.com", FirstName = "Мухаммад", LastName = "Рахимов", Status = "Active", Roles = ["Partner"], CountryCode = "TJ", CreatedAt = DateTime.UtcNow.AddDays(-45), EmailConfirmed = true },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000005"), Email = "tourist3@example.com", FirstName = "Li", LastName = "Wei", Status = "Blocked", Roles = ["Tourist"], CountryCode = "CN", CreatedAt = DateTime.UtcNow.AddDays(-30), EmailConfirmed = true },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000006"), Email = "tourist4@example.com", FirstName = "Sophie", LastName = "Müller", Status = "Active", Roles = ["Tourist"], CountryCode = "DE", CreatedAt = DateTime.UtcNow.AddDays(-15), EmailConfirmed = false },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000007"), Email = "partner3@example.com", FirstName = "Гулнора", LastName = "Саидова", Status = "PendingVerification", Roles = ["Partner"], CountryCode = "TJ", CreatedAt = DateTime.UtcNow.AddDays(-5), EmailConfirmed = true },
    ];

    public static readonly List<PropertyDto> Properties =
    [
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000003"), PartnerName = "Бахром Холиков", Type = "GuestHouse", TitleRu = "Гостевой дом «Памир»", TitleEn = "Pamir Guest House", Region = "ГБАО", PricePerNight = 150, Capacity = 8, Status = "Published", RatingAvg = 4.7m, ReviewsCount = 23, CreatedAt = DateTime.UtcNow.AddDays(-100), CoverPhotoUrl = "https://placehold.co/400x250" },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000003"), PartnerName = "Бахром Холиков", Type = "Yurt", TitleRu = "Юрточный лагерь «Мургаб»", TitleEn = "Murghab Yurt Camp", Region = "ГБАО", PricePerNight = 80, Capacity = 12, Status = "PendingReview", RatingAvg = 0m, ReviewsCount = 0, CreatedAt = DateTime.UtcNow.AddDays(-3), CoverPhotoUrl = "https://placehold.co/400x250" },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000004"), PartnerName = "Мухаммад Рахимов", Type = "Hostel", TitleRu = "Хостел «Душанбе Центр»", TitleEn = "Dushanbe Center Hostel", Region = "Душанбе", PricePerNight = 60, Capacity = 20, Status = "Published", RatingAvg = 4.2m, ReviewsCount = 11, CreatedAt = DateTime.UtcNow.AddDays(-80), CoverPhotoUrl = "https://placehold.co/400x250" },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000004"), PartnerName = "Мухаммад Рахимов", Type = "GuestHouse", TitleRu = "Дом у озера Искандеркуль", TitleEn = "Iskanderkul Lake House", Region = "Согдийская область", PricePerNight = 120, Capacity = 6, Status = "PendingReview", RatingAvg = 0m, ReviewsCount = 0, CreatedAt = DateTime.UtcNow.AddDays(-1), CoverPhotoUrl = "https://placehold.co/400x250" },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000007"), PartnerName = "Гулнора Саидова", Type = "Hotel", TitleRu = "Бутик-отель «Ваханская долина»", TitleEn = "Wakhan Valley Boutique Hotel", Region = "ГБАО", PricePerNight = 200, Capacity = 15, Status = "Draft", RatingAvg = 0m, ReviewsCount = 0, CreatedAt = DateTime.UtcNow.AddDays(-2), CoverPhotoUrl = null },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000003"), PartnerName = "Бахром Холиков", Type = "GuestHouse", TitleRu = "Гостевой дом в Хороге", TitleEn = "Khorog Guest House", Region = "ГБАО", PricePerNight = 100, Capacity = 5, Status = "Rejected", RatingAvg = 0m, ReviewsCount = 0, CreatedAt = DateTime.UtcNow.AddDays(-50), CoverPhotoUrl = "https://placehold.co/400x250" },
    ];

    public static readonly List<TourDto> Tours =
    [
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000003"), PartnerName = "Бахром Холиков", TitleRu = "Памирский тракт — полное путешествие", TitleEn = "Pamir Highway Full Journey", DurationDays = 14, PricePerPerson = 1200, MinGroupSize = 2, MaxGroupSize = 8, Status = "Published", RatingAvg = 4.9m, CreatedAt = DateTime.UtcNow.AddDays(-60) },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000004"), PartnerName = "Мухаммад Рахимов", TitleRu = "Фанские горы — треккинг", TitleEn = "Fan Mountains Trekking", DurationDays = 7, PricePerPerson = 600, MinGroupSize = 1, MaxGroupSize = 10, Status = "PendingReview", RatingAvg = 0m, CreatedAt = DateTime.UtcNow.AddDays(-2) },
        new() { Id = Guid.NewGuid(), PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000003"), PartnerName = "Бахром Холиков", TitleRu = "Ваханская долина — 5 дней", TitleEn = "Wakhan Valley 5 Days", DurationDays = 5, PricePerPerson = 500, MinGroupSize = 2, MaxGroupSize = 6, Status = "Published", RatingAvg = 4.6m, CreatedAt = DateTime.UtcNow.AddDays(-40) },
    ];

    public static readonly List<BookingDto> Bookings =
    [
        new() { Id = Guid.NewGuid(), BookingType = "Property", PropertyTitle = "Гостевой дом «Памир»", TouristId = Guid.Parse("10000000-0000-0000-0000-000000000001"), TouristName = "Иван Петров", TouristEmail = "tourist1@example.com", CheckIn = DateTime.Today.AddDays(5), CheckOut = DateTime.Today.AddDays(10), GuestsCount = 2, TotalPrice = 750, Currency = "TJS", Status = "Confirmed", CreatedAt = DateTime.UtcNow.AddDays(-7) },
        new() { Id = Guid.NewGuid(), BookingType = "Property", PropertyTitle = "Хостел «Душанбе Центр»", TouristId = Guid.Parse("10000000-0000-0000-0000-000000000002"), TouristName = "Emma Johnson", TouristEmail = "tourist2@example.com", CheckIn = DateTime.Today.AddDays(2), CheckOut = DateTime.Today.AddDays(4), GuestsCount = 1, TotalPrice = 120, Currency = "TJS", Status = "AwaitingPayment", HoldExpiresAt = DateTime.UtcNow.AddMinutes(8), CreatedAt = DateTime.UtcNow.AddMinutes(-7) },
        new() { Id = Guid.NewGuid(), BookingType = "Tour", TourTitle = "Памирский тракт — полное путешествие", TouristId = Guid.Parse("10000000-0000-0000-0000-000000000002"), TouristName = "Emma Johnson", TouristEmail = "tourist2@example.com", CheckIn = DateTime.Today.AddDays(20), CheckOut = DateTime.Today.AddDays(34), GuestsCount = 2, TotalPrice = 2400, Currency = "TJS", Status = "Confirmed", CreatedAt = DateTime.UtcNow.AddDays(-14) },
        new() { Id = Guid.NewGuid(), BookingType = "Property", PropertyTitle = "Гостевой дом «Памир»", TouristId = Guid.Parse("10000000-0000-0000-0000-000000000006"), TouristName = "Sophie Müller", TouristEmail = "tourist4@example.com", CheckIn = DateTime.Today.AddDays(-10), CheckOut = DateTime.Today.AddDays(-5), GuestsCount = 2, TotalPrice = 900, Currency = "TJS", Status = "CompletedTrip", CreatedAt = DateTime.UtcNow.AddDays(-25) },
        new() { Id = Guid.NewGuid(), BookingType = "Property", PropertyTitle = "Хостел «Душанбе Центр»", TouristId = Guid.Parse("10000000-0000-0000-0000-000000000001"), TouristName = "Иван Петров", TouristEmail = "tourist1@example.com", CheckIn = DateTime.Today.AddDays(-30), CheckOut = DateTime.Today.AddDays(-28), GuestsCount = 1, TotalPrice = 120, Currency = "TJS", Status = "Cancelled", CreatedAt = DateTime.UtcNow.AddDays(-35) },
    ];

    public static readonly List<PaymentDto> Payments =
    [
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), Provider = "Stripe", Amount = 750, Currency = "TJS", CommissionAmount = 90, Status = "Captured", CreatedAt = DateTime.UtcNow.AddDays(-7), TouristName = "Иван Петров" },
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), Provider = "KortiMilli", Amount = 2400, Currency = "TJS", CommissionAmount = 288, Status = "Captured", CreatedAt = DateTime.UtcNow.AddDays(-14), TouristName = "Emma Johnson" },
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), Provider = "Stripe", Amount = 900, Currency = "TJS", CommissionAmount = 108, Status = "Refunded", CreatedAt = DateTime.UtcNow.AddDays(-25), TouristName = "Sophie Müller" },
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), Provider = "Alif", Amount = 120, Currency = "TJS", CommissionAmount = 14.4m, Status = "Failed", CreatedAt = DateTime.UtcNow.AddDays(-35), TouristName = "Иван Петров" },
    ];

    public static readonly List<ReviewDto> Reviews =
    [
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), AuthorId = Guid.Parse("10000000-0000-0000-0000-000000000006"), AuthorName = "Sophie Müller", AuthorCountry = "DE", ObjectName = "Гостевой дом «Памир»", RatingCleanliness = 5, RatingLocation = 5, RatingAccuracy = 4, RatingHospitality = 5, RatingOverall = 4.8m, Text = "Замечательное место! Хозяин очень гостеприимный, виды потрясающие. Обязательно вернусь!", Status = "PendingModeration", CreatedAt = DateTime.UtcNow.AddDays(-1) },
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), AuthorId = Guid.Parse("10000000-0000-0000-0000-000000000001"), AuthorName = "Иван Петров", AuthorCountry = "RU", ObjectName = "Хостел «Душанбе Центр»", RatingCleanliness = 4, RatingLocation = 5, RatingAccuracy = 4, RatingHospitality = 4, RatingOverall = 4.3m, Text = "Хороший хостел в центре города. Чисто, удобно, персонал помогает с информацией.", Status = "Published", CreatedAt = DateTime.UtcNow.AddDays(-20) },
        new() { Id = Guid.NewGuid(), BookingId = Guid.NewGuid(), AuthorId = Guid.Parse("10000000-0000-0000-0000-000000000002"), AuthorName = "Emma Johnson", AuthorCountry = "US", ObjectName = "Хостел «Душанбе Центр»", RatingCleanliness = 3, RatingLocation = 4, RatingAccuracy = 3, RatingHospitality = 4, RatingOverall = 3.5m, Text = "Spam spam buy cheap products!!!", Status = "PendingModeration", CreatedAt = DateTime.UtcNow.AddDays(-2) },
    ];

    public static readonly List<GbaoApplicationDto> GbaoApplications =
    [
        new() { Id = Guid.NewGuid(), TouristId = Guid.Parse("10000000-0000-0000-0000-000000000001"), TouristName = "Иван Петров", TouristEmail = "tourist1@example.com", FullName = "Иван Алексеевич Петров", Nationality = "Российская Федерация", PassportNumber = "****3421", TripStartDate = DateTime.Today.AddDays(15), TripEndDate = DateTime.Today.AddDays(30), RouteDescription = "Душанбе → Хорог → Мургаб → Ишкашим", PassportScanUrl = "https://placehold.co/600x400", Status = "Submitted", CreatedAt = DateTime.UtcNow.AddDays(-2) },
        new() { Id = Guid.NewGuid(), TouristId = Guid.Parse("10000000-0000-0000-0000-000000000002"), TouristName = "Emma Johnson", TouristEmail = "tourist2@example.com", FullName = "Emma Rose Johnson", Nationality = "United States of America", PassportNumber = "****8812", TripStartDate = DateTime.Today.AddDays(20), TripEndDate = DateTime.Today.AddDays(34), RouteDescription = "Pamir Highway full route", PassportScanUrl = "https://placehold.co/600x400", Status = "InReview", OperatorComment = "Документы получены, на проверке", CreatedAt = DateTime.UtcNow.AddDays(-5) },
        new() { Id = Guid.NewGuid(), TouristId = Guid.Parse("10000000-0000-0000-0000-000000000006"), TouristName = "Sophie Müller", TouristEmail = "tourist4@example.com", FullName = "Sophie Anna Müller", Nationality = "Germany", PassportNumber = "****7755", TripStartDate = DateTime.Today.AddDays(-15), TripEndDate = DateTime.Today.AddDays(-5), RouteDescription = "Wakhan Valley trek", PassportScanUrl = "https://placehold.co/600x400", Status = "Approved", OperatorComment = "Пермит одобрен", CreatedAt = DateTime.UtcNow.AddDays(-20) },
    ];

    public static readonly List<RouteDto> Routes =
    [
        new() { Id = Guid.NewGuid(), Name = "Памирский тракт", Description = "Главный маршрут через ГБАО: Душанбе — Калаи-Хумб — Хорог — Мургаб — Ишкашим", Difficulty = "Hard", EstimatedDays = 14, CoverPhotoUrl = "https://placehold.co/600x300", Status = "Open", Region = "ГБАО" },
        new() { Id = Guid.NewGuid(), Name = "Фанские горы", Description = "Треккинговые маршруты в Фанских горах: Артуч — Куликалон — Алло", Difficulty = "Medium", EstimatedDays = 7, CoverPhotoUrl = "https://placehold.co/600x300", Status = "Open", Region = "Согдийская область" },
        new() { Id = Guid.NewGuid(), Name = "Ваханская долина", Description = "Ваханская долина вдоль Афганской границы", Difficulty = "Hard", EstimatedDays = 5, CoverPhotoUrl = "https://placehold.co/600x300", Status = "Open", Region = "ГБАО" },
        new() { Id = Guid.NewGuid(), Name = "Перевал Хабурабад", Description = "Перевал 4344м на пути к Мургабу", Difficulty = "Hard", EstimatedDays = 1, CoverPhotoUrl = null, Status = "Caution", Region = "ГБАО" },
    ];

    public static readonly List<LocationDto> PendingLocations =
    [
        new() { Id = Guid.NewGuid(), Name = "Заправочная станция Калаи-Хумб", Type = "GasStation", Region = "ГБАО", Lat = 38.45, Lng = 70.46, Description = "Единственная заправка в районе, работает 24/7", Verified = false, CreatedAt = DateTime.UtcNow.AddDays(-1) },
        new() { Id = Guid.NewGuid(), Name = "Медпункт в Мургабе", Type = "Medical", Region = "ГБАО", Lat = 38.17, Lng = 73.97, Description = "Небольшой медпункт, базовая помощь", Verified = false, CreatedAt = DateTime.UtcNow.AddDays(-3) },
    ];

    public static readonly List<AuditLogDto> AuditLogs =
    [
        new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"), UserName = "Алишер Каримов", Action = "ModerateProperty", EntityType = "Property", EntityId = Guid.NewGuid(), IpAddress = "192.168.1.10", CreatedAt = DateTime.UtcNow.AddMinutes(-30) },
        new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000002"), UserName = "Зарина Назарова", Action = "ModerateReview", EntityType = "Review", EntityId = Guid.NewGuid(), IpAddress = "192.168.1.20", CreatedAt = DateTime.UtcNow.AddHours(-2) },
        new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"), UserName = "Алишер Каримов", Action = "BlockUser", EntityType = "User", EntityId = Guid.Parse("10000000-0000-0000-0000-000000000005"), IpAddress = "192.168.1.10", CreatedAt = DateTime.UtcNow.AddDays(-1) },
        new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"), UserName = "Алишер Каримов", Action = "UpdateSettings", EntityType = "AppSettings", EntityId = null, IpAddress = "192.168.1.10", CreatedAt = DateTime.UtcNow.AddDays(-2) },
        new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000001"), UserName = "Алишер Каримов", Action = "UpdateGbaoStatus", EntityType = "GbaoApplication", EntityId = Guid.NewGuid(), IpAddress = "192.168.1.10", CreatedAt = DateTime.UtcNow.AddDays(-3) },
        new() { Id = Guid.NewGuid(), UserId = Guid.Parse("00000000-0000-0000-0000-000000000002"), UserName = "Зарина Назарова", Action = "ModerateProperty", EntityType = "Property", EntityId = Guid.NewGuid(), IpAddress = "192.168.1.20", CreatedAt = DateTime.UtcNow.AddDays(-4) },
    ];

    public static DashboardSummaryDto GetDashboardSummary() => new()
    {
        BookingsLast30Days = 47,
        BookingsChangePercent = 12,
        RevenueLast30Days = 18650,
        RevenueChangePercent = 8,
        NewPartnersLast30Days = 3,
        PartnersChangePercent = -5,
        ActiveListings = 42,
        ListingsChangePercent = 15,
        PendingProperties = Properties.Count(p => p.Status == "PendingReview"),
        PendingReviews = Reviews.Count(r => r.Status == "PendingModeration"),
        PendingGbaoApplications = GbaoApplications.Count(g => g.Status is "Submitted" or "InReview"),
        BookingsByDay = Enumerable.Range(0, 30).Select(i => new BookingChartPoint
        {
            Date = DateTime.Today.AddDays(-29 + i).ToString("dd.MM"),
            Count = Random.Shared.Next(0, 6)
        }).ToList(),
        BookingsByRegion =
        [
            new() { Region = "ГБАО", Count = 28 },
            new() { Region = "Душанбе", Count = 11 },
            new() { Region = "Согдийская область", Count = 6 },
            new() { Region = "Другие", Count = 2 }
        ],
        RecentBookings = Bookings.Take(5).Select(b => new RecentBookingDto
        {
            Id = b.Id,
            TouristName = b.TouristName,
            ObjectName = b.PropertyTitle ?? b.TourTitle ?? "—",
            CheckIn = b.CheckIn,
            TotalPrice = b.TotalPrice,
            Status = b.Status
        }).ToList()
    };

    public static readonly AppSettingsDto DefaultSettings = new();

    public static readonly List<ContentPageDto> ContentPages =
    [
        new() { Id = Guid.NewGuid(), Slug = "about", TitleRu = "О проекте", TitleEn = "About", TitleTj = "Дар бораи лоиҳа", ContentRu = "<p>SafarTJ — цифровая туристическая платформа Таджикистана.</p>", ContentEn = "<p>SafarTJ is Tajikistan's digital tourism platform.</p>", ContentTj = "<p>SafarTJ — платформаи рақамии туристии Тоҷикистон аст.</p>", UpdatedAt = DateTime.UtcNow.AddDays(-10) },
        new() { Id = Guid.NewGuid(), Slug = "visa-info", TitleRu = "Визовая информация", TitleEn = "Visa Information", TitleTj = "Маълумот дар бораи виза", ContentRu = "<p>Гражданам большинства стран для въезда в Таджикистан необходима виза.</p>", ContentEn = "<p>Citizens of most countries need a visa to enter Tajikistan.</p>", ContentTj = "<p>Шаҳрвандони аксари кишварҳо барои воридшавӣ ба Тоҷикистон виза лозим доранд.</p>", UpdatedAt = DateTime.UtcNow.AddDays(-5) },
        new() { Id = Guid.NewGuid(), Slug = "faq", TitleRu = "Часто задаваемые вопросы", TitleEn = "FAQ", TitleTj = "Саволҳои зиёд додашаванда", ContentRu = "<p>Q: Нужен ли GBAO-пермит? A: Да, для посещения ГБАО иностранцам требуется специальное разрешение.</p>", ContentEn = "<p>Q: Is GBAO permit required? A: Yes, foreigners need a special permit to visit GBAO.</p>", ContentTj = "<p>С: Оё иҷозатномаи GBAO лозим аст? Дж: Бале, хориҷиён барои боздид аз ВМКБ иҷозатномаи махсус лозим доранд.</p>", UpdatedAt = DateTime.UtcNow.AddDays(-15) },
    ];
}
