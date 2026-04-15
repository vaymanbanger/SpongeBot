namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GradeSheet;

/// <summary>
/// Результат выполнения задания обучающимся
/// </summary>
public class LearnerAssignmentResultData
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Оценка
    /// </summary>
    public float? Rate { get; set; }
}
