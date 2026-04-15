using NgSoftware.SpongeBot.Context.Entities.Contracts;

namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Результат выполнения задания обучающимся
/// </summary>
public class AssignmentResult : BaseAuditEntity
{
    /// <summary>
    /// Идентификатор обучающегося
    /// </summary>
    public int LearnerId { get; set; }

    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Оценка
    /// </summary>
    public float? Rate { get; set; }

    /// <summary>
    /// Навигационное свойство: обучающийся
    /// </summary>
    public Learner? Learner { get; set; }

    /// <summary>
    /// Навигационное свойство: назначение задания в группе
    /// </summary>
    public GroupAssignment? GroupAssignment { get; set; }
}
