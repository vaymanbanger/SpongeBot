namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель формы редактирования задания группы
/// </summary>
public class GroupAssignmentEditFormViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Идентификатор задания группы
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Задания группы (для позиционирования)
    /// </summary>
    public IReadOnlyCollection<GroupAssignmentViewModel> GroupAssignments { get; set; } = [];

    /// <summary>
    /// Модель формы редактирования
    /// </summary>
    public GroupAssignmentEditViewModel EditModel { get; set; } = new();
}
