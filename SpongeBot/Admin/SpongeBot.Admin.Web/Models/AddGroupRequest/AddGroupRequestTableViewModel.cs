namespace NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

/// <summary>
/// Модель запроса на создание группы с полями, нужными для отображения списком
/// </summary>
public class AddGroupRequestTableViewModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название (номер) группы
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание для группы
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Количество студентов
    /// </summary>
    public int LearnersCount { get; set; }
}
