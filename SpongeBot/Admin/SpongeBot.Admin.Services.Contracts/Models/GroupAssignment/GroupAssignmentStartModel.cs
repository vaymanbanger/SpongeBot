namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель запуска задания в группе
/// </summary>
public class GroupAssignmentStartModel
{
    /// <summary>
    /// Идентификатор задания группы
    /// </summary>
    public int GroupAssignmentId { get; set; }

    /// <summary>
    /// Дата начала приёма работ
    /// </summary>
    public DateTimeOffset StartDate { get; set; }

    /// <summary>
    /// Дата окончания приёма работ
    /// </summary>
    public DateTimeOffset EndDate { get; set; }
}
