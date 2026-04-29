namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

/// <summary>
/// Модель группы
/// </summary>
public class GroupModelWithLearnersCount : GroupBaseModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Внешний идентификатор группы
    /// </summary>
    public Guid ExternalId { get; set; }

    /// <summary>
    /// Количество учеников
    /// </summary>
    public int LearnerCount { get; set; }
}
