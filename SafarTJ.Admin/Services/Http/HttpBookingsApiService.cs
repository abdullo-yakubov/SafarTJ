using SafarTJ.Admin.Models.Bookings;
using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Http;

public class HttpBookingsApiService(HttpClient http) : BaseHttpService(http), IBookingsApiService
{
    public Task<PagedResult<BookingDto>> GetBookingsAsync(BookingFilter filter) =>
        GetAsync<PagedResult<BookingDto>>($"/admin/bookings?status={filter.Status}&page={filter.Page}&pageSize={filter.PageSize}");

    public Task<BookingDto> GetBookingAsync(Guid id) =>
        GetAsync<BookingDto>($"/admin/bookings/{id}");

    public Task CancelBookingAsync(Guid id, BookingCancelRequest request) =>
        PostAsync($"/bookings/{id}/cancel", request);
}
