namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GradeSheet;

/// <summary>
/// Модель ведомости группы
/// </summary>
public class GradeSheetModel
{
    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Список заданий группы
    /// </summary>
    public IReadOnlyCollection<AssignmentGradeModel> Assignments { get; set; } = Array.Empty<AssignmentGradeModel>();

    /// <summary>
    /// Список обучающихся
    /// </summary>
    public IReadOnlyCollection<LearnerGradeModel> Learners { get; set; } = Array.Empty<LearnerGradeModel>();
}
