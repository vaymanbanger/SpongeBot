namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

/// <summary>
/// Базовая сервисная модель задания
/// </summary>
public class AssignmentBaseModel
{
    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Список требований к заданию
    /// </summary>
    public string Checklist { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// ID привязанных верифаеров
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}
