namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models;

/// <summary>
///
/// </summary>
public class GroupModel : GroupBaseModel
{
    /// <summary>
    ///
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Навигационное свойство: список учеников
    /// </summary>
    public ICollection<Learner> Learners { get; set; } = new List<Learner>();
}
