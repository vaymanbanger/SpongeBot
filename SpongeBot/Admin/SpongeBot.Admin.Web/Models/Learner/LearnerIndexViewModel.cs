namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель страницы Index для контроллера Learner
/// </summary>
public sealed class LearnerIndexViewModel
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
    /// Обучающиеся группы
    /// </summary>
    public IReadOnlyCollection<GroupMemberViewModel> Learners { get; set; } = [];
}
