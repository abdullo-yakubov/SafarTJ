using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SafarTJ.Application.Interfaces;
using SafarTJ.Domain.Entities;

namespace SafarTJ.Infrastructure.Jobs;

public class ExpireStaleBookingsJob
{
    private readonly IApplicationDbContext _db;
    private readonly ILogger<ExpireStaleBookingsJob> _logger;

    public ExpireStaleBookingsJob(IApplicationDbContext db, ILogger<ExpireStaleBookingsJob> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        var now = DateTimeOffset.UtcNow;
        var stale = await _db.Bookings
            .Where(b => b.Status == BookingStatus.Pending && b.HoldExpiresAt < now)
            .ToListAsync();

        foreach (var booking in stale)
        {
            booking.Status = BookingStatus.Expired;
            _db.BookingStatusHistories.Add(new BookingStatusHistory
            {
                BookingId = booking.Id,
                Status = BookingStatus.Expired,
                Comment = "Soft-hold expired automatically."
            });
        }

        if (stale.Count > 0)
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Expired {Count} stale bookings.", stale.Count);
        }
    }
}

// MOCK IMPLEMENTATION — replace with real NationalBank of Tajikistan currency API
public class UpdateCurrencyRatesJob
{
    private readonly IApplicationDbContext _db;
    private readonly ILogger<UpdateCurrencyRatesJob> _logger;

    public UpdateCurrencyRatesJob(IApplicationDbContext db, ILogger<UpdateCurrencyRatesJob> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        var mockRates = new Dictionary<string, decimal> { { "USD", 10.90m }, { "EUR", 11.80m }, { "RUB", 0.12m } };
        var setting = await _db.AppSettings.FindAsync("currency_rates");
        if (setting is null)
        {
            _db.AppSettings.Add(new AppSetting
            {
                Key = "currency_rates",
                Value = System.Text.Json.JsonSerializer.Serialize(mockRates),
                Description = "TJS exchange rates — MOCK, update with real API"
            });
        }
        else
        {
            setting.Value = System.Text.Json.JsonSerializer.Serialize(mockRates);
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("[MOCK] Currency rates updated.");
    }
}
