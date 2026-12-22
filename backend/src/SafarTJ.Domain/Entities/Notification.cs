namespace SafarTJ.Domain.Entities;

public class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Body { get; set; }
    public bool IsRead { get; set; }
    public string Channel { get; set; } = NotificationChannel.Email;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public User User { get; set; } = null!;
}

public static class NotificationChannel
{
    public const string Email = "Email";
    public const string Sms = "SMS";
    public const string Push = "Push";
}
