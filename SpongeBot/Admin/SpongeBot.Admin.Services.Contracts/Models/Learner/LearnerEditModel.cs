namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель редактирования ученика
/// </summary>
public sealed class LearnerEditModel : BaseLearnerModel
{
    /// <summary>
    /// Идентификатор ученика
    /// </summary>
    public int Id { get; set; }
}
