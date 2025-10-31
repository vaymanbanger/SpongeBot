using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Context.Entities.Contracts;

/// <summary>
/// Модель сущности с аудитом
/// </summary>
public abstract class BaseAuditEntity : IEntitySoftDeleted, IEntityWithId
{
    /// <inheritdoc cref="IEntityWithId"/>
    public int Id { get; set; }

    /// <inheritdoc cref="IEntitySoftDeleted"/>
    public DateTimeOffset? DeletedAt { get; set; }

}
