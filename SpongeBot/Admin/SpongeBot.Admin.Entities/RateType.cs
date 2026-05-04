using System.ComponentModel.DataAnnotations;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Тип оценки
/// </summary>
public enum RateType
{
    /// <summary>
    /// Бинарная система оценивания
    /// </summary>
    [Display(Name = "Зачет/Незачет")]
    Binary = 0,

    /// <summary>
    /// Пятибалльная шкала
    /// </summary>
    [Display(Name = "Пятибалльная шкала")]
    FivePointScale = 1
}
