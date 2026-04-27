using NgSoftware.SpongeBot.Admin.Web.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель ведомости оценок
/// </summary>
public class GradeSheetViewModel
{
    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Список заданий с оценками
    /// </summary>
    public IReadOnlyCollection<AssignmentGradeViewModel> Assignments { get; set; } = [];

    /// <summary>
    /// Список учеников с оценками
    /// </summary>
    public IReadOnlyCollection<LearnerGradeViewModel> Learners { get; set; } = [];
}
