namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

/// <summary>
/// Фильтр модели задания по имени и статусу
/// </summary>
public class AssignmentModelFilter
{
    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Статус ( удален/не удален )
    /// </summary>
    public bool OnlyDeleted { get; set; }
}
