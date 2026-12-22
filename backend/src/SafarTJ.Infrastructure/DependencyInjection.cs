using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SafarTJ.Application.Interfaces;
using SafarTJ.Infrastructure.Jobs;
using SafarTJ.Infrastructure.Persistence;
using SafarTJ.Infrastructure.Services;
using StackExchange.Redis;

namespace SafarTJ.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config.GetConnectionString("DefaultConnection")!;

        services.AddDbContext<ApplicationDbContext>(options =>
            options
                .UseNpgsql(connStr, npgsql =>
                {
                    npgsql.UseNetTopologySuite();
                    npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                })
                .UseSnakeCaseNamingConvention()
        );

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        // Redis
        var redisConn = config.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConn));
        services.AddScoped<ICacheService, RedisCacheService>();

        // Services
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailService, ConsoleEmailService>();
        services.AddScoped<ISmsService, ConsoleSmsService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        // Payment providers
        services.AddScoped<IPaymentProvider, StripePaymentProvider>();
        services.AddScoped<IPaymentProvider, KortiMilliPaymentProvider>();
        services.AddScoped<PaymentProviderFactory>();

        // Hangfire
        services.AddHangfire(hf => hf
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(c => c.UseNpgsqlConnection(connStr)));

        services.AddHangfireServer();
        services.AddScoped<ExpireStaleBookingsJob>();
        services.AddScoped<UpdateCurrencyRatesJob>();

        return services;
    }
}
