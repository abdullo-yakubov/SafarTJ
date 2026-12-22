namespace SafarTJ.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string? ProviderTransactionId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal CommissionAmount { get; set; }
    public string Status { get; set; } = PaymentStatus.Initiated;
    public string? IdempotencyKey { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Booking Booking { get; set; } = null!;
}

public static class PaymentProvider
{
    public const string KortiMilli = "KortiMilli";
    public const string Alif = "Alif";
    public const string Stripe = "Stripe";
}

public static class PaymentStatus
{
    public const string Initiated = "Initiated";
    public const string Authorized = "Authorized";
    public const string Captured = "Captured";
    public const string Failed = "Failed";
    public const string Refunded = "Refunded";
}
