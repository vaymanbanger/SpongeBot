namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;

/// <summary>
/// Полная модель запроса на добавление задачи
/// </summary>
/// <remarks>Используется для обновления и для отображения полных данных</remarks>
public class AssignmentModel : AssignmentCreateModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }
}
