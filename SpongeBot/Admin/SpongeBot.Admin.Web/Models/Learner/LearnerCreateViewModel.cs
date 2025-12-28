namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель создания ученика
/// </summary>
public sealed class LearnerCreateViewModel : BaseLearnerViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }
}
