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
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Название задания
    /// </summary>
    public string AssignmentName { get; set; } = string.Empty;

    /// <summary>
    /// Задания группы (для позиционирования)
    /// </summary>
    public IReadOnlyCollection<GroupAssignmentViewModel> GroupAssignments { get; set; } = [];

    /// <summary>
    /// Модель формы редактирования
    /// </summary>
    public GroupAssignmentEditViewModel EditModel { get; set; } = new();

    /// <summary>Выбранное существующее задание группы для позиционирования</summary>
    public int? SelectedExistingAssignmentId { get; set; }

    /// <summary>Направление вставки относительно выбранного задания</summary>
    public InsertPosition InsertPosition { get; set; } = InsertPosition.After;
}
