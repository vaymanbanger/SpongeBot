namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

/// <summary>
/// Модель задания сервисного слоя
/// </summary>
/// <remarks>Используется только для отображения пользователю</remarks>
public class AssignmentServiceTableModel : AssignmentBaseModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
}
