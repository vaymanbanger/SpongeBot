namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель задания группы для отображения в выпадающих списках
/// </summary>
public class GroupAssignmentModel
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
