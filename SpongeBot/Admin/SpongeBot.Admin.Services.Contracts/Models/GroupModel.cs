namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

/// <summary>
/// Модель группы
/// </summary>
public class GroupModel : GroupBaseModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Количество учеников
    /// </summary>
    public int LearnerCount { get; set; }
}
