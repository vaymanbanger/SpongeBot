namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Ошибки при попытке доступа к несуществующему объекту
/// </summary>
public class SpongeBobNotFoundException : SpongeBobException
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBobNotFoundException"/>
    /// </summary>
    public SpongeBobNotFoundException(string message)
        : base(message)
    {

    }
}
