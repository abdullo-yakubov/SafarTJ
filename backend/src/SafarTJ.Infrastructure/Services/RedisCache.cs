using System.Text.Json;
using Microsoft.Extensions.Logging;
using SafarTJ.Application.Interfaces;
using StackExchange.Redis;

namespace SafarTJ.Infrastructure.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _db;
    private readonly ILogger<RedisCacheService> _logger;

    public RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger)
    {
        _db = redis.GetDatabase();
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        var value = await _db.StringGetAsync(key);
        if (value.IsNullOrEmpty) return default;
        return JsonSerializer.Deserialize<T>((string)value!);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan expiry, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(value);
        await _db.StringSetAsync(key, json, expiry);
    }

    public Task RemoveAsync(string key, CancellationToken ct = default) => _db.KeyDeleteAsync(key);

    public Task<bool> ExistsAsync(string key, CancellationToken ct = default) => _db.KeyExistsAsync(key);

    public async Task IncrementAsync(string key, TimeSpan expiry, CancellationToken ct = default)
    {
        await _db.StringIncrementAsync(key);
        await _db.KeyExpireAsync(key, expiry);
    }

    public async Task<long> GetCounterAsync(string key, CancellationToken ct = default)
    {
        var val = await _db.StringGetAsync(key);
        return val.IsNullOrEmpty ? 0 : (long)val;
    }
}
