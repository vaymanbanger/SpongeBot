namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель для добавления студента в уже созданную группу
/// </summary>
public class GroupLearnerCreateModel : LearnerCreateModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }
}
