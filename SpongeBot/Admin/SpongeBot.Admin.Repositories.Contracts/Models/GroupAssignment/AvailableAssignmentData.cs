namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

/// <summary>
/// Данные доступного задания для группы
/// </summary>
public class AvailableAssignmentData
{
    /// <summary>
    /// Идентификатор назначения задания в группе (заполняется для незапущенных заданий)
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание задания
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Количество дней для выполнения
    /// </summary>
    public int WorkDays { get; set; }

    /// <summary>
    /// Текст описания для Telegram
    /// </summary>
    public string TelegramPresenter { get; set; } = string.Empty;

    /// <summary>
    /// Изображение задания
    /// </summary>
    public byte[]? Picture { get; set; }

    /// <summary>
    /// Идентификаторы привязанных верификаторов
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}