
namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель группы
/// </summary>
public class GroupViewModel : GroupBaseViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Внешний идентификатор
    /// </summary>
    public Guid ExternalId { get; set; }

    /// <summary>
    /// Количество учеников
    /// </summary>
    public int LearnerCount { get; set; }
}
