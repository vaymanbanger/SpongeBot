using System.ComponentModel.DataAnnotations;
using NgSoftware.SpongeBot.Admin.Web.Attributes;
using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Базовая модель обучающегося для контроллеров
/// </summary>
public class BaseLearnerViewModel
{
    /// <summary>
    /// Имя
    /// </summary>
    [Required(ErrorMessage = "Имя не должно быть пустым")]
    [StringLengthWithConstants(EntityConstants.ShortLength)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия
    /// </summary>
    [Required(ErrorMessage = "Фамилия не должна быть пустой")]
    [StringLengthWithConstants(EntityConstants.ShortLength)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Отчество
    /// </summary>
    [StringLengthWithConstants(EntityConstants.ShortLength)]
    public string? Patronymic { get; set; }
}
