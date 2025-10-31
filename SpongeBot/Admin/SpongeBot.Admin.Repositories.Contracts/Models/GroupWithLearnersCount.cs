using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

/// <summary>
/// Модель группы с количеством учеников
/// </summary>
public class GroupWithLearnersCount : IEntityWithId, IEntitySoftDeleted
{
    /// <inheritdoc/>
    public int Id { get; set; }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный идентификатор Telegram чата группы
    /// </summary>
    public long TelegramChatId  { get; set; }

    /// <summary>
    /// Количество учеников
    /// </summary>
    public int LearnerCount { get; set; }

    /// <inheritdoc cref="IEntitySoftDeleted"/>
    public DateTimeOffset? DeletedAt { get; set; }
}
