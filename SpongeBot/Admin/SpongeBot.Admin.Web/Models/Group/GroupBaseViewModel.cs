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
    [Required]
    [StringLengthWithConstants(EntityConstants.MediumLength)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    [Required(AllowEmptyStrings = true)]
    [StringLengthWithConstants(EntityConstants.LongLength)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный идентификатор Telegram чата группы
    /// </summary>
    [Required(AllowEmptyStrings = true)]
    public long TelegramChatId  { get; set; }
}
