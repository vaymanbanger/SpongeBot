namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель создания ученика
/// </summary>
public class LearnerCreateViewModel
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
