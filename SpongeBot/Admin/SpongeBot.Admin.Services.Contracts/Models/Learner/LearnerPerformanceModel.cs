namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель успеваемости обучающегося
/// </summary>
public class LearnerPerformanceModel
{
    /// <summary>
    /// Имя обучающегося
    /// </summary>
    public string LearnerName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор обучающегося
    /// </summary>
    public int LearnerId { get; set; }

    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Задания
    /// </summary>
    public List<AssignmentPerformanceModel> Assignments { get; set; } = new();
}
