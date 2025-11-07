using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

/// <summary>
/// Модель создания группы
/// </summary>
public class GroupCreateModel : GroupBaseModel
{
    /// <summary>
    /// Идентификаторы <see cref="Learner"/>
    /// </summary>
    public ICollection<int> LearnersIds { get; set; } =  new List<int>();
}
