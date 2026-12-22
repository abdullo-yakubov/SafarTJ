using Microsoft.Extensions.Logging;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Infrastructure.Services;

// MOCK IMPLEMENTATION — replace with real Stripe API client
public class StripePaymentProvider : IPaymentProvider
{
    private readonly ILogger<StripePaymentProvider> _logger;

    public StripePaymentProvider(ILogger<StripePaymentProvider> logger) => _logger = logger;

    public string ProviderName => "Stripe";

    public Task<InitiatePaymentResult> InitiateAsync(PaymentRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("[STRIPE MOCK] Initiating payment for booking {BookingId}, amount {Amount} {Currency}",
            request.BookingId, request.Amount, request.Currency);

        var fakeTransactionId = $"pi_mock_{Guid.NewGuid():N}";
        var fakePaymentUrl = $"https://checkout.stripe.com/pay/mock#{request.IdempotencyKey}";

        return Task.FromResult(new InitiatePaymentResult(fakeTransactionId, fakePaymentUrl, "Initiated"));
    }

    public Task<bool> ValidateWebhookSignatureAsync(string payload, string signature)
    {
        _logger.LogInformation("[STRIPE MOCK] Validating webhook signature");
        // MOCK IMPLEMENTATION — always returns true for testing
        return Task.FromResult(true);
    }

    public Task<string> GetStatusAsync(string providerTransactionId, CancellationToken ct = default)
    {
        return Task.FromResult("Captured");
    }
}

// MOCK IMPLEMENTATION — replace with real KortiMilli/Alif API client
public class KortiMilliPaymentProvider : IPaymentProvider
{
    private readonly ILogger<KortiMilliPaymentProvider> _logger;

    public KortiMilliPaymentProvider(ILogger<KortiMilliPaymentProvider> logger) => _logger = logger;

    public string ProviderName => "KortiMilli";

    public Task<InitiatePaymentResult> InitiateAsync(PaymentRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("[KORTIMILLI MOCK] Initiating payment for booking {BookingId}, amount {Amount} {Currency}",
            request.BookingId, request.Amount, request.Currency);

        var fakeTransactionId = $"km_mock_{Guid.NewGuid():N}";
        var fakePaymentUrl = $"https://kortimilli.tj/pay/mock#{request.IdempotencyKey}";

        return Task.FromResult(new InitiatePaymentResult(fakeTransactionId, fakePaymentUrl, "Initiated"));
    }

    public Task<bool> ValidateWebhookSignatureAsync(string payload, string signature)
    {
        _logger.LogInformation("[KORTIMILLI MOCK] Validating webhook signature");
        return Task.FromResult(true);
    }

    public Task<string> GetStatusAsync(string providerTransactionId, CancellationToken ct = default)
    {
        return Task.FromResult("Captured");
    }
}

public class PaymentProviderFactory
{
    private readonly IEnumerable<IPaymentProvider> _providers;

    public PaymentProviderFactory(IEnumerable<IPaymentProvider> providers) => _providers = providers;

    public IPaymentProvider GetProvider(string providerName) =>
        _providers.FirstOrDefault(p => p.ProviderName.Equals(providerName, StringComparison.OrdinalIgnoreCase))
        ?? throw new InvalidOperationException($"Payment provider '{providerName}' not found.");
}
