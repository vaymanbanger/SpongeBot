namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Базовый класс исключений
/// </summary>
public abstract class SpongeBobException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBobException"/>
    /// </summary>
    protected SpongeBobException() { }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBobException"/> с указанием
    /// сообщения об ошибке
    /// </summary>
    protected SpongeBobException(string message)
        : base(message) { }
}
