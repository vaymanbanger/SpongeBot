namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель ученика
/// </summary>
public sealed class LearnerIndexViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Обучающиеся группы
    /// </summary>
    public IReadOnlyCollection<GroupMemberViewModel> Learners { get; set; } = [];
}
