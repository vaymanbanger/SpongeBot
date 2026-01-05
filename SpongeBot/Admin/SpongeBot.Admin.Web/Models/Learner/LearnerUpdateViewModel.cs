namespace NgSoftware.SpongeBot.Admin.Web.Models.Learner;

/// <summary>
/// Модель страницы Update для контроллера Learner
/// </summary>
public sealed class LearnerUpdateViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Название группы
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Модель ученика для обновления
    /// </summary>
    public LearnerEditViewModel Learner { get; set; } = new();
}
