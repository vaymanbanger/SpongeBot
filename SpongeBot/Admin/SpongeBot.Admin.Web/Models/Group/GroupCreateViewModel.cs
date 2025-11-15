namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель для создания/редактирования группы
/// </summary>
public class GroupCreateViewModel : GroupBaseViewModel
{
    /// <summary>
    /// Ученики
    /// </summary>
    public string Learners { get; set; } =  string.Empty;
}
