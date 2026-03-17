using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TerminalDictionary.Application.Services;
using TerminalDictionary.Infrastructure.Data;
using TerminalDictionary.Infrastructure.Services;

namespace TerminalDictionary.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Регистрация DbContext
        services.AddDbContext<DellinDictionaryDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            
            if (string.IsNullOrEmpty(connectionString))
            {
                // Fallback для разработки
                connectionString = "Host=localhost;Database=TerminalDictionary;Username=postgres;Password=postgres";
            }
            
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
                
                npgsqlOptions.MigrationsAssembly(typeof(DellinDictionaryDbContext).Assembly.FullName);
            });
            
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        // Регистрация сервисов
        services.AddScoped<ITerminalImportService>(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<TerminalImportService>>();
            var dbContext = provider.GetRequiredService<DellinDictionaryDbContext>();
            var config = provider.GetRequiredService<IConfiguration>();
            
            return new TerminalImportService(logger, dbContext, config);
        });

        return services;
    }
}