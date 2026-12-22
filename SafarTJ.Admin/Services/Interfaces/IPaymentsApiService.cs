using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Models.Payments;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IPaymentsApiService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(string period);
    Task<PagedResult<PaymentDto>> GetPaymentsAsync(PaymentFilter filter);
    Task<List<PartnerPayoutDto>> GetPartnerPayoutsAsync();
    Task MarkPayoutPaidAsync(Guid partnerId);
}
