using SafarTJ.Admin.Models.Bookings;
using SafarTJ.Admin.Models.Common;
using SafarTJ.Admin.Services.Interfaces;

namespace SafarTJ.Admin.Services.Mocks;

public class MockBookingsApiService : IBookingsApiService
{
    private readonly List<BookingDto> _bookings = MockFixtures.Bookings;

    public async Task<PagedResult<BookingDto>> GetBookingsAsync(BookingFilter filter)
    {
        await Task.Delay(200);
        var query = _bookings.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(b => b.Status == filter.Status);

        if (filter.DateFrom.HasValue)
            query = query.Where(b => b.CreatedAt >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            query = query.Where(b => b.CreatedAt <= filter.DateTo.Value);

        var total = query.Count();
        var items = query.OrderByDescending(b => b.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToList();

        return new PagedResult<BookingDto>
        {
            Items = items, TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)filter.PageSize),
            Page = filter.Page, PageSize = filter.PageSize
        };
    }

    public async Task<BookingDto> GetBookingAsync(Guid id)
    {
        await Task.Delay(150);
        return _bookings.FirstOrDefault(b => b.Id == id) ?? throw new ApiException(404, "Бронирование не найдено");
    }

    public async Task CancelBookingAsync(Guid id, BookingCancelRequest request)
    {
        await Task.Delay(300);
        var booking = _bookings.FirstOrDefault(b => b.Id == id) ?? throw new ApiException(404, "Бронирование не найдено");
        booking.Status = "Cancelled";
        booking.StatusHistory.Add(new BookingStatusHistoryDto
        {
            Id = Guid.NewGuid(), Status = "Cancelled", ChangedBy = "Admin",
            ChangedAt = DateTime.UtcNow, Comment = request.Reason
        });
    }
}
