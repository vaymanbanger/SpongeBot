namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель задания группы для выпадающих списков
/// </summary>
public class GroupAssignmentViewModel
{
    /// <summary>
    /// Идентификатор задания группы
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;


    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
