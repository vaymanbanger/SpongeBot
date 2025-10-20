namespace NgSoftware.SpongeBot.Context;

/// <summary>
/// Конфигурирование контекста
/// </summary>
public interface ISpongeBotContextConfiguration
{
    /// <summary>
    /// Строка подключения
    /// </summary>
    string ConnectionString { get; }
}
