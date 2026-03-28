namespace NgSoftware.SpongeBot.Admin.Web.Models.Assignment;

/// <summary>
/// Полная модель запроса задания
/// </summary>
/// <remarks>Используется для обновления и для отображения полных данных</remarks>
public class AssignmentViewModel : AssignmentCreateViewModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Изображение в виде массива байтов
    /// </summary>
    public byte[]? Picture { get; set; }
}
