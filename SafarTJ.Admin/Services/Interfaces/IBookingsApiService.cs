using SafarTJ.Admin.Models.Bookings;
using SafarTJ.Admin.Models.Common;

namespace SafarTJ.Admin.Services.Interfaces;

public interface IBookingsApiService
{
    Task<PagedResult<BookingDto>> GetBookingsAsync(BookingFilter filter);
    Task<BookingDto> GetBookingAsync(Guid id);
    Task CancelBookingAsync(Guid id, BookingCancelRequest request);
}
