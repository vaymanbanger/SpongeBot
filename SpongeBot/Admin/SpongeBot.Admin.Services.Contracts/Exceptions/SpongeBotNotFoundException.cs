namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Ошибки при попытке доступа к несуществующему объекту
/// </summary>
public class SpongeBotNotFoundException : SpongeBotException
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBotNotFoundException"/>
    /// </summary>
    public SpongeBotNotFoundException(string message)
        : base(message)
    {

    }
}
