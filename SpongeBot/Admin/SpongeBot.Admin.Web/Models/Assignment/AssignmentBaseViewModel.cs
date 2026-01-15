using System.ComponentModel.DataAnnotations;
using NgSoftware.SpongeBot.Admin.Web.Attributes;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Assignment;

/// <summary>
/// Базовые поля моделей представления запроса на добавление задания
/// </summary>
public class AssignmentBaseViewModel
{
    /// <summary>
    /// Название
    /// </summary>
    [Required(ErrorMessage = "Название не должно быть пустым")]
    [StringLengthWithConstants(EntityConstants.ShortLength)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Список требований к заданию
    /// </summary>
    [StringLengthWithConstants(EntityConstants.LongLength)]
    public string? Checklist { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    [StringLengthWithConstants(EntityConstants.LongLength)]
    public string Description { get; set; } = string.Empty;
}
