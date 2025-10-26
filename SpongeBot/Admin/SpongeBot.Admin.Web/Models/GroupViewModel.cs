namespace NgSoftware.SpongeBot.Admin.Web.Models;

/// <summary>
/// Модель группы
/// </summary>
public class GroupViewModel
{
    /// <summary>
    /// Идентификатор группы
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
    /// Количество учеников
    /// </summary>
    public int LearnersCount { get; set; }
}
