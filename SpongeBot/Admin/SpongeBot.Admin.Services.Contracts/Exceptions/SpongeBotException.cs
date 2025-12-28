namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Базовый класс исключений
/// </summary>
public abstract class SpongeBotException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBotException"/> с указанием
    /// сообщения об ошибке
    /// </summary>
    protected SpongeBotException(string message)
        : base(message) { }
}
