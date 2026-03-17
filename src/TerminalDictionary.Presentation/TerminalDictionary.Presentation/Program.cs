using TerminalDictionary.Application.BackgroundServices;
using TerminalDictionary.Infrastructure;
using TerminalDictionary.Infrastructure.Data;

var builder = Host.CreateApplicationBuilder(args);

// Конфигурация
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Логирование
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Регистрация слоев
builder.Services.AddInfrastructure(builder.Configuration);

// Регистрация фоновой службы
builder.Services.AddHostedService<TerminalImportBackgroundService>();

// Health Checks
builder.Services.AddHealthChecks()
    .AddNpgSql(
        name: "database",
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection") 
            ?? "Host=localhost;Database=TerminalDictionary;Username=postgres;Password=postgres",
        tags: new[] { "ready" });

var host = builder.Build();

// Применение миграций при запуске (в production лучше использовать отдельный процесс)
if (builder.Environment.IsDevelopment())
{
    using var scope = host.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<DellinDictionaryDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await host.RunAsync();