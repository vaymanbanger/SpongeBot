using NgSoftware.SpongeBot.Admin.Web.Attributes;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Assignment;

/// <summary>
/// Модель представления создания задания
/// </summary>
public class AssignmentCreateViewModel : AssignmentBaseViewModel
{
    /// <summary>
    /// Изображение, связанное с заданием
    /// </summary>
    public byte[]? Picture { get; set; }

    /// <summary>
    /// Специфичный для Telegram текст описания
    /// </summary>
    [StringLengthWithConstants(EntityConstants.LongLength)]
    public string TelegramPresenter { get; set; } = string.Empty;

    /// <summary>
    /// Иконка задания
    /// </summary>
    [StringLengthWithConstants(EntityConstants.IconLength)]
    public string? Icon { get; set; } = string.Empty;
}
