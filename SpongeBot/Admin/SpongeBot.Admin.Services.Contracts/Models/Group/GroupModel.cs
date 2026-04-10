namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;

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
    /// Внешний уникальный идентификатор группы
    /// </summary>
    public Guid ExternalId { get; set; }

    /// <summary>
    /// Навигационное свойство: список учеников
    /// </summary>
    public ICollection<Entities.Learner> Learners { get; set; } = new List<Entities.Learner>();
}
