namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

/// <summary>
/// Модель создания задания
/// </summary>
public class AssignmentCreateModel : AssignmentBaseModel
{
    /// <summary>
    /// Изображение, связанное с заданием
    /// </summary>
    public byte[]? Picture { get; set; }

    /// <summary>
    /// Специфичный для Telegram текст описания
    /// </summary>
    public string TelegramPresenter { get; set; } = string.Empty;

    /// <summary>
    /// Иконка задания
    /// </summary>
    public string Icon { get; set; } = string.Empty;
}
