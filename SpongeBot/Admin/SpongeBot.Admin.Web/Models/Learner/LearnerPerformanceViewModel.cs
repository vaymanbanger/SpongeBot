namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель производительности обучающегося
/// </summary>
public class LearnerPerformanceViewModel
{
    /// <summary>
    /// Имя обучающегося
    /// </summary>
    public string LearnerName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Список заданий с результатами
    /// </summary>
    public List<AssignmentPerformanceCardViewModel> Assignments { get; set; } = new();
}
