namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;

/// <summary>
/// Фильтр задания по имени и статусу
/// </summary>
public class AssignmentFilter
{
    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Статус ( удален/не удален )
    /// </summary>
    public bool WithDeleted { get; set; }
}
