namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;

/// <summary>
/// Фильтр модели запроса на создание группы
/// </summary>
public class AddGroupRequestModelFilter
{
    /// <summary>
    /// Название группы
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
