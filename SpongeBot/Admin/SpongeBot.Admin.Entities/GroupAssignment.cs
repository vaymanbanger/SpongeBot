using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Задания в группе
/// </summary>
public class GroupAssignment : BaseAuditEntity
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }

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
    /// Навигационное свойство: группа
    /// </summary>
    public Group? Group { get; set; }

    /// <summary>
    /// Навигационное свойство: задание
    /// </summary>
    public Assignment? Assignment { get; set; }

    /// <summary>
    /// Навигационное свойство: результаты выполнения задания
    /// </summary>
    public ICollection<AssignmentResult> Results { get; set; } = new List<AssignmentResult>();
}
