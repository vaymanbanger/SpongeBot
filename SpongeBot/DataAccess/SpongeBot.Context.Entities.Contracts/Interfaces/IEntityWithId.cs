namespace NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

/// <summary>
/// Сущность с идентификатором
/// </summary>
public interface IEntityWithId : IEntity
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; set; }
}
