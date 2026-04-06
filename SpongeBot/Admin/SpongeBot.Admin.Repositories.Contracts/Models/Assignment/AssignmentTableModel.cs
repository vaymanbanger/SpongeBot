namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;

/// <summary>
/// Модель задания, имеющая только поля, нужные для отображения списком
/// </summary>
public class AssignmentTableModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// ID привязанных верифаеров
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}
