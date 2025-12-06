namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель создания ученика
/// </summary>
public class LearnerCreateModel : BaseLearnerModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }
}
