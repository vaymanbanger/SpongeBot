using System.ComponentModel.DataAnnotations;
using NgSoftware.SpongeBot.Admin.Web.Attributes;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Базовая модель для группы
/// </summary>
public class GroupBaseViewModel
{
    /// <summary>
    /// Название
    /// </summary>
    [Required(ErrorMessage = "Название не должно быть пустым")]
    [StringLengthWithConstants(EntityConstants.ShortLength)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    [StringLengthWithConstants(EntityConstants.LongLength)]
    public string? Description { get; set; }

    /// <summary>
    /// Уникальный идентификатор Telegram чата группы
    /// </summary>
    public long? TelegramChatId { get; set; }

    /// <summary>
    /// Внешний идентификатор
    /// </summary>
    public Guid ExternalId { get; set; }
}
