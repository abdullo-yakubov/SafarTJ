using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Payments;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpPaymentsApiService(HttpClient http) : BaseHttpService(http), IPaymentsApiService
{
    public Task<DashboardSummaryDto> GetDashboardSummaryAsync(string period) =>
        GetAsync<DashboardSummaryDto>($"/admin/dashboard/summary?period={period}");

    public Task<PagedResult<PaymentDto>> GetPaymentsAsync(PaymentFilter filter) =>
        GetAsync<PagedResult<PaymentDto>>($"/admin/payments?status={filter.Status}&provider={filter.Provider}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task<List<PartnerPayoutDto>> GetPartnerPayoutsAsync() =>
        GetAsync<List<PartnerPayoutDto>>("/admin/payments/payouts");

    public Task MarkPayoutPaidAsync(Guid partnerId) =>
        PostAsync($"/admin/payments/payouts/{partnerId}/mark-paid");
}
