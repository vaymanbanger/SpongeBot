namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель незапущенного назначения задания в группе
/// </summary>
public class NotStartedGroupAssignmentModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string AssignmentName { get; set; } = string.Empty;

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
    /// Изображение задания (base64 строка)
    /// </summary>
    public string? Picture { get; set; }

    /// <summary>
    /// Идентификаторы привязанных верификаторов
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}
