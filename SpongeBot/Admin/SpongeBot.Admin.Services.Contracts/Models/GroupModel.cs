using NgSoftware.SpongeBot.Admin.Entities;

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
    /// Навигационное свойство: список учеников
    /// </summary>
    public ICollection<Learner> Learners { get; set; } = new List<Learner>();
}
