namespace SafarTJ.Application.Interfaces;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
    Task SendPasswordResetAsync(string to, string resetToken, CancellationToken ct = default);
    Task SendBookingConfirmationAsync(string to, Guid bookingId, CancellationToken ct = default);
}
