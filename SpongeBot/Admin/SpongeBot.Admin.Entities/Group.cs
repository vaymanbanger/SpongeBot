using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Группа
/// </summary>
public class Group : BaseAuditEntity
{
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
    public Guid ExternalId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Навигационное свойство: список учеников
    /// </summary>
    public ICollection<Learner> Learners { get; set; } = new List<Learner>();

    /// <summary>
    /// Навигационное свойство: назначения заданий в группе
    /// </summary>
    public ICollection<GroupAssignment> GroupAssignments { get; set; } = new List<GroupAssignment>();
}
