using NgSoftware.SpongeBot.Admin.Web.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель ведомости оценок
/// </summary>
public class GradeSheetViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Показывать элементы управления для редактирования
    /// </summary>
    public bool ShowEditControls { get; set; }

    /// <summary>
    /// Список заданий с оценками
    /// </summary>
    public IReadOnlyCollection<AssignmentGradeViewModel> Assignments { get; set; } = [];

    /// <summary>
    /// Список учеников с оценками
    /// </summary>
    public IReadOnlyCollection<LearnerGradeViewModel> Learners { get; set; } = [];
}
