using NgSoftware.SpongeBot.Admin.Web.Attributes;
using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Assignment;

/// <summary>
/// Модель представления создания задания
/// </summary>
public class AssignmentCreateViewModel : AssignmentBaseViewModel
{
    /// <summary>
    /// Файл изображения, связанное с заданием
    /// </summary>
    public IFormFile? PictureFile { get; set; }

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

    /// <summary>
    /// Выбранные верифаеры
    /// </summary>
    public List<Guid> SelectedVerifierIds { get; set; } = [];

    /// <summary>
    /// Все верифаеры
    /// </summary>
    public List<VerifierViewModel> AvailableVerifiers { get; set; } = [];
}
