using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Payments;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockPaymentsApiService : IPaymentsApiService
{
    private readonly List<PaymentDto> _payments = MockFixtures.Payments;

    private readonly List<PartnerPayoutDto> _payouts =
    [
        new() { PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000003"), PartnerName = "Бахром Холиков", BusinessName = "Pamir Travel", PendingBalance = 1350, TotalPaid = 5200, LastPayoutAt = DateTime.UtcNow.AddDays(-14) },
        new() { PartnerId = Guid.Parse("10000000-0000-0000-0000-000000000004"), PartnerName = "Мухаммад Рахимов", BusinessName = "Dushanbe Hostel", PendingBalance = 420, TotalPaid = 1800, LastPayoutAt = DateTime.UtcNow.AddDays(-14) },
    ];

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(string period)
    {
        await Task.Delay(300);
        return MockFixtures.GetDashboardSummary();
    }

    public async Task<PagedResult<PaymentDto>> GetPaymentsAsync(PaymentFilter filter)
    {
        await Task.Delay(200);
        var query = _payments.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(p => p.Status == filter.Status);

        if (!string.IsNullOrWhiteSpace(filter.Provider))
            query = query.Where(p => p.Provider == filter.Provider);

        if (filter.DateFrom.HasValue)
            query = query.Where(p => p.CreatedAt >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            query = query.Where(p => p.CreatedAt <= filter.DateTo.Value);

        var total = query.Count();
        var items = query.OrderByDescending(p => p.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<PaymentDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task<List<PartnerPayoutDto>> GetPartnerPayoutsAsync()
    {
        await Task.Delay(200);
        return _payouts;
    }

    public async Task MarkPayoutPaidAsync(Guid partnerId)
    {
        await Task.Delay(300);
        var payout = _payouts.FirstOrDefault(p => p.PartnerId == partnerId);
        if (payout != null)
        {
            payout.TotalPaid += payout.PendingBalance;
            payout.PendingBalance = 0;
            payout.LastPayoutAt = DateTime.UtcNow;
        }
    }
}
