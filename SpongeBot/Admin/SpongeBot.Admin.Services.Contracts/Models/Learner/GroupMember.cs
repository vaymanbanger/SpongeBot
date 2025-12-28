namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель ученика
/// </summary>
public sealed class GroupMember : BaseLearnerModel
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
