namespace NgSoftware.SpongeBot.Admin.Web.Models.Group;

/// <summary>
/// Модель детальной информации о группе
/// </summary>
public class GroupDetailsViewModel
{
    /// <summary>
    /// Модель группы
    /// </summary>
    public GroupViewModel Group { get; set; } = null!;

    /// <summary>
    /// Ведомость оценок
    /// </summary>
    public GradeSheetViewModel GradeSheet { get; set; } = null!;
}