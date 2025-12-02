namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.AddGroupRequest;

/// <summary>
/// Фильтрация запросов на создание групп
/// </summary>
public class AddGroupRequestFilter
{
    /// <summary>
    /// Название группы
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
