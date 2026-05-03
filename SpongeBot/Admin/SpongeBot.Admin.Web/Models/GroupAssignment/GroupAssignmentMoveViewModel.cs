namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель представления перемещения назначения задания в группе
/// </summary>
public class GroupAssignmentMoveViewModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Новый порядок задания в группе
    /// </summary>
    public int NewOrder { get; set; }
}