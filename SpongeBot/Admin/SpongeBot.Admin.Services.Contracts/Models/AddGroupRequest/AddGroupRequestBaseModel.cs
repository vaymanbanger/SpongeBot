namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

/// <summary>
/// Базовые поля моделей запроса на добавление группы
/// </summary>
public class AddGroupRequestBaseModel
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
