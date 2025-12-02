using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Запрос на добавление группы
/// </summary>
public class AddGroupRequest : BaseAuditEntity
{
    /// <summary>
    /// Название (номер) группы
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание для группы
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Список студентов
    /// </summary>
    public string Learners { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор чата в телеграме
    /// </summary>
    public long TelegramChatId { get; set; }

    /// <summary>
    /// Количество студентов
    /// </summary>
    /// <remarks>Должно вычисляться при добавлении/изменении</remarks>
    public int LearnersCount { get; set; }
}
