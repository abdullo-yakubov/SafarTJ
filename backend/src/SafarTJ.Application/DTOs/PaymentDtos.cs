namespace SafarTJ.Application.DTOs;

public record InitiatePaymentRequest(string Provider);

public record InitiatePaymentResponse(string PaymentUrl, Guid PaymentId);

public record PaymentDto(
    Guid Id,
    Guid BookingId,
    string Provider,
    string? ProviderTransactionId,
    decimal Amount,
    string Currency,
    decimal CommissionAmount,
    string Status,
    DateTimeOffset CreatedAt
);
