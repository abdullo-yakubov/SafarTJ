using Microsoft.Extensions.Logging;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Infrastructure.Services;

// MOCK IMPLEMENTATION — replace with real SendGrid/Postmark client
public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger) => _logger = logger;

    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL MOCK] To: {To} | Subject: {Subject}", to, subject);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string to, string resetToken, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL MOCK] Password reset for {To}: token={Token}", to, resetToken);
        return Task.CompletedTask;
    }

    public Task SendBookingConfirmationAsync(string to, Guid bookingId, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL MOCK] Booking confirmation for {To}: bookingId={BookingId}", to, bookingId);
        return Task.CompletedTask;
    }
}
