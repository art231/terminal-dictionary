using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TerminalDictionary.Application.Services;

namespace TerminalDictionary.Application.BackgroundServices;

public class TerminalImportBackgroundService : BackgroundService
{
    private readonly ILogger<TerminalImportBackgroundService> _logger;
    private readonly ITerminalImportService _terminalImportService;
    private readonly TimeSpan _interval = TimeSpan.FromDays(1);
    private readonly TimeSpan _initialDelay = TimeSpan.FromMinutes(2); // Задержка перед первым запуском
    private readonly TimeZoneInfo _moscowTimeZone;

    public TerminalImportBackgroundService(
        ILogger<TerminalImportBackgroundService> logger,
        ITerminalImportService terminalImportService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _terminalImportService = terminalImportService ?? throw new ArgumentNullException(nameof(terminalImportService));
        
        try
        {
            _moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            _moscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Terminal Import Background Service запущен.");

        // Задержка перед первым запуском
        await Task.Delay(_initialDelay, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _moscowTimeZone);
                
                // Проверяем, что сейчас 02:00 MSK
                if (now.Hour == 2 && now.Minute == 0)
                {
                    _logger.LogInformation("Начинается ежедневный импорт терминалов в {Time}", now);
                    
                    var importedCount = await _terminalImportService.ImportTerminalsAsync(stoppingToken);
                    
                    _logger.LogInformation("Импорт завершен. Загружено {Count} терминалов.", importedCount);
                    
                    // Ждем 1 час, чтобы не запускать импорт несколько раз в течение часа
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
                else
                {
                    // Проверяем каждую минуту
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Terminal Import Background Service остановлен.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в Terminal Import Background Service: {ErrorMessage}", ex.Message);
                
                // Ждем 5 минут перед повторной попыткой при ошибке
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Terminal Import Background Service останавливается...");
        await base.StopAsync(cancellationToken);
    }
}