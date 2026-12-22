namespace SafarTJ.Application.Interfaces;

public interface IPaymentProvider
{
    string ProviderName { get; }
    Task<InitiatePaymentResult> InitiateAsync(PaymentRequest request, CancellationToken ct = default);
    Task<bool> ValidateWebhookSignatureAsync(string payload, string signature);
    Task<string> GetStatusAsync(string providerTransactionId, CancellationToken ct = default);
}

public record PaymentRequest(
    Guid BookingId,
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    string ReturnUrl
);

public record InitiatePaymentResult(
    string ProviderTransactionId,
    string PaymentUrl,
    string Status
);
