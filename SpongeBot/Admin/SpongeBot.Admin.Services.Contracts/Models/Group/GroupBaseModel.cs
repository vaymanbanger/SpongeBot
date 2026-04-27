namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

/// <summary>
/// Базовая модель группы
/// </summary>
public class GroupBaseModel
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
    /// Внешний идентификатор группы
    /// </summary>
    public Guid ExternalId { get; set; }
}
