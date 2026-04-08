namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель ученика
/// </summary>
public sealed class GroupMemberViewModel : BaseLearnerViewModel
{
    /// <summary>
    /// Идентификатор ученика
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Флаг удаления участника группы
    /// </summary>
    public bool IsDeleted { get; set; }
}
