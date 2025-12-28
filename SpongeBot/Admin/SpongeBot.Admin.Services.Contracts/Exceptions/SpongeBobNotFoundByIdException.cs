using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;

/// <summary>
/// Ошибки при попытке доступа к несуществующему объекту по идентификатору
/// </summary>
public class SpongeBobNotFoundByIdException<TEntity> : SpongeBotNotFoundException
    where TEntity : IEntityWithId
{
    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBobNotFoundByIdException{TEntity}"/>
    /// </summary>
    public SpongeBobNotFoundByIdException(int id)
        : base($"Не удалось найти объект {typeof(TEntity)} по идентификатору {id}")
    {

    }
}
