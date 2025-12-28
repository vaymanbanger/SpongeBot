namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Базовая модель обучающегося для контроллеров
/// </summary>
public class BaseLearnerViewModel
{
    /// <summary>
    /// Имя
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Отчество
    /// </summary>
    public string? Patronymic { get; set; }
}
