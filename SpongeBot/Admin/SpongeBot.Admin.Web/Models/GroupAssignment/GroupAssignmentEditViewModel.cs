using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель представления редактирования назначения задания в группе
/// </summary>
public class GroupAssignmentEditViewModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string AssignmentName { get; set; } = string.Empty;

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTimeOffset? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTimeOffset? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}