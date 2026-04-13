using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Задание
/// </summary>
public class Assignment : BaseAuditEntity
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
    /// Изображение, связанное с заданием
    /// </summary>
    public byte[]? Picture { get; set; }

    /// <summary>
    /// Количество дней, для выполнения
    /// </summary>
    public int WorkDays { get; set; }

    /// <summary>
    /// Специфичный для Telegram текст описания
    /// </summary>
    public string TelegramPresenter { get; set; } = string.Empty;

    /// <summary>
    /// Список требований к заданию
    /// </summary>
    public string Checklist { get; set; } = string.Empty;

    /// <summary>
    /// Иконка задания
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// ID привязанных верифаеров
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];

    /// <summary>
    /// Навигационное свойство: назначения задания в группах
    /// </summary>
    public ICollection<GroupAssignment> GroupAssignments { get; set; } = new List<GroupAssignment>();
}
