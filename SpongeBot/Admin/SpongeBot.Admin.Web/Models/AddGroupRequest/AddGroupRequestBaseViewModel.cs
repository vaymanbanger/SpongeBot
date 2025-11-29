namespace NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;

/// <summary>
/// Базовые поля моделей представления запроса на добавление группы
/// </summary>
public class AddGroupRequestBaseViewModel
{
    /// <summary>
    /// Название (номер) группы
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание для группы
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
