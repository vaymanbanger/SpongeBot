namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель перемещения назначения задания в группе
/// </summary>
public class GroupAssignmentMoveModel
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