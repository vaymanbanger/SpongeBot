using System.ComponentModel.DataAnnotations;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель формы запуска задания
/// </summary>
public class GroupAssignmentStartViewModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    [Required(ErrorMessage = "Выберите задание")]
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Дата начала приёма работ
    /// </summary>
    [Required(ErrorMessage = "Укажите дату начала")]
    public DateTimeOffset StartDate { get; set; }

    /// <summary>
    /// Дата окончания приёма работ
    /// </summary>
    [Required(ErrorMessage = "Укажите дату окончания")]
    public DateTimeOffset EndDate { get; set; }
}
