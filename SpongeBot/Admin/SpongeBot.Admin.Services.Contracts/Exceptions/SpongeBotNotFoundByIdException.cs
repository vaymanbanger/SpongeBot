using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Ошибки при попытке доступа к несуществующему объекту по идентификатору
/// </summary>
public class SpongeBotNotFoundByIdException<TEntity> : SpongeBotNotFoundException
    where TEntity : IEntityWithId
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBotNotFoundByIdException{TEntity}"/>
    /// </summary>
    public SpongeBotNotFoundByIdException(int id)
        : base($"Не удалось найти объект {typeof(TEntity)} по идентификатору {id}")
    {

    }
}
