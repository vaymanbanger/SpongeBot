using NgSoftware.SpongeBot.Admin.Web.Components.SharedModels;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;

/// <summary>
/// Модель вкладки
/// </summary>
public sealed class TabModel
{
    /// <summary>
    /// Отображаемый текст
    /// </summary>
    public string DisplayText { get; set; } = string.Empty;

    /// <summary>
    /// Ссылка на действие
    /// </summary>
    public ActionLink ActionLink { get; set; }

    /// <summary>
    /// Флаг активности вкладки.
    /// </summary>
    /// <value>Если вкладка активна - <c>true</c>, иначе <c>false</c></value>
    public bool IsActive { get; set; }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TabModel"/>
    /// </summary>
    public TabModel()
    {
        ActionLink = new(string.Empty,
            string.Empty);
    }
}
