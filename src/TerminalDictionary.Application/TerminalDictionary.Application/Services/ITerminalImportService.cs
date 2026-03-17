using TerminalDictionary.Domain.Entities;

namespace TerminalDictionary.Application.Services;

public interface ITerminalImportService
{
    /// <summary>
    /// Загружает терминалы из JSON файла и сохраняет в базу данных
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Количество загруженных терминалов</returns>
    Task<int> ImportTerminalsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Загружает терминалы из указанного JSON файла
    /// </summary>
    /// <param name="filePath">Путь к JSON файлу</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список загруженных терминалов</returns>
    Task<List<Office>> LoadTerminalsFromJsonAsync(string filePath, CancellationToken cancellationToken = default);
}