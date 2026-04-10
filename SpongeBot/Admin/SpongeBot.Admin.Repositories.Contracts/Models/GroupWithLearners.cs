using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Context.Entities.Contracts.Interfaces;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models;

/// <summary>
/// Модель группы с учениками
/// </summary>
public class GroupWithLearners : IEntityWithId, IEntitySoftDeleted
{
    /// <inheritdoc cref="IEntityWithId"/>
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
    public long TelegramChatId { get; set; }

    /// <summary>
    /// Внешний уникальный идентификатор группы
    /// </summary>
    public Guid ExternalId { get; set; }

    /// <summary>
    /// <see cref="Learner"/>
    /// </summary>
    public required IEnumerable<Learner> Learners { get; set; }

    /// <inheritdoc cref="IEntitySoftDeleted"/>
    public DateTimeOffset? DeletedAt { get; set; }
}
