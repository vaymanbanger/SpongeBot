namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель доступного задания для добавления в группу
/// </summary>
public class AvailableAssignmentModel
{
    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание задания
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Идентификаторы привязанных верификаторов
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}