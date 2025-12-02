namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;

/// <summary>
/// Модель запроса на добавление группы, имеющая только поля, нужные для отображения списком
/// </summary>
public class AddGroupRequestTableModel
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
