namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Студент с идентификатором
/// </summary>
/// <remarks>Используется для обновления</remarks>
public class LearnerModelWithId : LearnerCreateModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
}
