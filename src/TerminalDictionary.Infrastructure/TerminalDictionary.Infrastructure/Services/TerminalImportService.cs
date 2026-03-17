using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using TerminalDictionary.Application.Services;
using TerminalDictionary.Domain.Entities;
using TerminalDictionary.Domain.ValueObjects;
using TerminalDictionary.Infrastructure.Data;

namespace TerminalDictionary.Infrastructure.Services;

public class TerminalImportService : ITerminalImportService
{
    private readonly ILogger<TerminalImportService> _logger;
    private readonly DellinDictionaryDbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly string _jsonFilePath;

    public TerminalImportService(
        ILogger<TerminalImportService> logger,
        DellinDictionaryDbContext dbContext,
        IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        
        // Получаем путь к файлу из конфигурации или используем путь по умолчанию
        var configPath = _configuration["ImportSettings:JsonFilePath"];
        if (!string.IsNullOrEmpty(configPath))
        {
            // Если путь относительный, преобразуем его в абсолютный относительно текущей директории
            if (!Path.IsPathRooted(configPath))
            {
                // Пытаемся найти файл в нескольких возможных местах
                var possiblePaths = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), configPath),
                    Path.Combine(AppContext.BaseDirectory, configPath),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configPath)
                };
                
                foreach (var possiblePath in possiblePaths)
                {
                    if (File.Exists(possiblePath))
                    {
                        _jsonFilePath = possiblePath;
                        _logger.LogInformation("Найден JSON файл по пути: {Path}", _jsonFilePath);
                        break;
                    }
                }
                
                // Если файл не найден ни в одном из возможных путей, используем первый вариант
                if (string.IsNullOrEmpty(_jsonFilePath))
                {
                    _jsonFilePath = possiblePaths[0];
                }
            }
            else
            {
                _jsonFilePath = configPath;
            }
        }
        else
        {
            // Путь по умолчанию
            _jsonFilePath = Path.Combine(AppContext.BaseDirectory, "files", "terminals.json");
        }
        
        _logger.LogInformation("Используемый путь к JSON файлу: {Path}", _jsonFilePath);
    }

    public async Task<int> ImportTerminalsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Начинается импорт терминалов из JSON файла...");

            // Загружаем терминалы из JSON
            var terminals = await LoadTerminalsFromJsonAsync(_jsonFilePath, cancellationToken);
            
            _logger.LogInformation("Загружено {Count} терминалов из JSON", terminals.Count);

            // Удаляем старые записи
            var oldCount = await _dbContext.Offices.CountAsync(cancellationToken);
            await ClearExistingTerminalsAsync(cancellationToken);
            
            _logger.LogInformation("Удалено {OldCount} старых записей", oldCount);

            // Сохраняем новые терминалы
            await SaveTerminalsAsync(terminals, cancellationToken);
            
            _logger.LogInformation("Сохранено {NewCount} новых терминалов", terminals.Count);

            return terminals.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка импорта терминалов: {ErrorMessage}", ex.Message);
            throw;
        }
    }

    public async Task<List<Office>> LoadTerminalsFromJsonAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"JSON файл не найден: {filePath}");
        }

        try
        {
            var jsonContent = await File.ReadAllTextAsync(filePath, cancellationToken);
            
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var jsonTerminals = JsonSerializer.Deserialize<List<JsonTerminal>>(jsonContent, options);

            if (jsonTerminals == null || jsonTerminals.Count == 0)
            {
                _logger.LogWarning("JSON файл не содержит данных или пуст");
                return new List<Office>();
            }

            var offices = new List<Office>();

            foreach (var jsonTerminal in jsonTerminals)
            {
                try
                {
                    var office = MapJsonToOffice(jsonTerminal);
                    offices.Add(office);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Ошибка при маппинге терминала {Code}: {ErrorMessage}", 
                        jsonTerminal.Code, ex.Message);
                }
            }

            return offices;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Ошибка десериализации JSON файла: {ErrorMessage}", ex.Message);
            throw;
        }
    }

    private async Task ClearExistingTerminalsAsync(CancellationToken cancellationToken)
    {
        // Используем raw SQL для быстрого удаления всех записей
        await _dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE offices RESTART IDENTITY CASCADE", cancellationToken);
    }

    private async Task SaveTerminalsAsync(List<Office> terminals, CancellationToken cancellationToken)
    {
        if (terminals.Count == 0)
        {
            return;
        }

        // Используем Bulk Insert для производительности
        await _dbContext.Offices.AddRangeAsync(terminals, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private Office MapJsonToOffice(JsonTerminal jsonTerminal)
    {
        // Парсим координаты
        var coordinates = new Coordinates(
            jsonTerminal.Coordinates?.Latitude ?? 0,
            jsonTerminal.Coordinates?.Longitude ?? 0);

        // Создаем адрес
        var address = new Address(
            jsonTerminal.Address?.Country ?? string.Empty,
            jsonTerminal.Address?.Region ?? string.Empty,
            jsonTerminal.Address?.City ?? string.Empty,
            jsonTerminal.Address?.Street ?? string.Empty,
            jsonTerminal.Address?.House ?? string.Empty,
            jsonTerminal.Address?.Building,
            jsonTerminal.Address?.Block,
            jsonTerminal.Address?.PostalCode);

        // Парсим телефоны
        var phones = new List<Phone>();
        if (jsonTerminal.Phones != null)
        {
            foreach (var jsonPhone in jsonTerminal.Phones)
            {
                var phone = new Phone(
                    jsonPhone.Number ?? string.Empty,
                    jsonPhone.Extension,
                    jsonPhone.Comment);
                phones.Add(phone);
            }
        }

        // Парсим тип терминала
        OfficeType? officeType = null;
        if (!string.IsNullOrEmpty(jsonTerminal.Type))
        {
            if (Enum.TryParse<OfficeType>(jsonTerminal.Type, true, out var parsedType))
            {
                officeType = parsedType;
            }
        }

        var office = new Office(
            jsonTerminal.Code,
            jsonTerminal.CityCode,
            jsonTerminal.Uuid,
            officeType,
            jsonTerminal.CountryCode ?? "RU",
            coordinates,
            address,
            jsonTerminal.WorkTime ?? string.Empty,
            phones);

        return office;
    }

    // Классы для десериализации JSON
    private class JsonTerminal
    {
        public string? Code { get; set; }
        public int CityCode { get; set; }
        public string? Uuid { get; set; }
        public string? Type { get; set; }
        public string? CountryCode { get; set; }
        public JsonCoordinates? Coordinates { get; set; }
        public JsonAddress? Address { get; set; }
        public string? WorkTime { get; set; }
        public List<JsonPhone>? Phones { get; set; }
    }

    private class JsonCoordinates
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    private class JsonAddress
    {
        public string? Country { get; set; }
        public string? Region { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? House { get; set; }
        public string? Building { get; set; }
        public string? Block { get; set; }
        public string? PostalCode { get; set; }
    }

    private class JsonPhone
    {
        public string? Number { get; set; }
        public string? Extension { get; set; }
        public string? Comment { get; set; }
    }
}