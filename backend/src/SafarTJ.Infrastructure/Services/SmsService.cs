using Microsoft.Extensions.Logging;
using SafarTJ.Application.Interfaces;

namespace SafarTJ.Infrastructure.Services;

// MOCK IMPLEMENTATION — replace with real SMS provider (Tcell/Megafon Tajikistan API)
public class ConsoleSmsService : ISmsService
{
    private readonly ILogger<ConsoleSmsService> _logger;

    public ConsoleSmsService(ILogger<ConsoleSmsService> logger) => _logger = logger;

    public Task SendOtpAsync(string phone, string code, CancellationToken ct = default)
    {
        _logger.LogInformation("[SMS MOCK] OTP to {Phone}: {Code}", phone, code);
        return Task.CompletedTask;
    }
}
