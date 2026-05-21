using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Assignment;

/// <summary>
/// Модель задания для ведомости
/// </summary>
public class AssignmentGradeViewModel
{
    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Цвет задания
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Дата начала
    /// </summary>
    public DateTimeOffset? StartDate { get; set; }

    /// <summary>
    /// Дата окончания
    /// </summary>
    public DateTimeOffset? EndDate { get; set; }

    /// <summary>
    /// Тип оценивания
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
