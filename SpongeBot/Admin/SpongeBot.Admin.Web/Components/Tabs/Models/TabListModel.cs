namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;

/// <summary>
/// Модель компонента "Список вкладок"
/// </summary>
public sealed class TabListModel
{
    /// <summary>
    /// Список вкладок
    /// </summary>
    public List<TabModel> Tabs { get; set; } = [];
}
