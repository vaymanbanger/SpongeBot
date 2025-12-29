using NgSoftware.SpongeBot.Admin.Web.Components.SharedModels;
using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs;

/// <summary>
/// Контекст для определения группы вкладок
/// </summary>
public sealed class TabGroupContext
{
    private readonly IRouteBasedTabProvider[] providers;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TabGroupContext"/>
    /// </summary>
    public TabGroupContext(IEnumerable<IRouteBasedTabProvider> providers)
    {
        this.providers = providers.ToArray();
    }

    /// <summary>
    /// Получает список вкладок для текущего маршрута
    /// </summary>
    /// <param name="currentAction">Текущее действие</param>
    /// <param name="currentRoute">Текущий маршрут</param>
    public List<TabModel> GetTabListForCurrentRoute(string currentRoute, ActionLink currentAction)
    {
        List<TabModel>? tabs = null;

        _ = providers.FirstOrDefault(x => x.TryProvideTabsForRoute(currentRoute, out tabs));

        if (tabs == null)
        {
            throw new InvalidOperationException($"Не найден провайдер вкладок для маршрута: {currentRoute}");
        }

        var currentTub = tabs.FirstOrDefault(x => currentAction.IsSameAction(x.ActionLink));

        if (currentTub == null)
        {
            throw new InvalidOperationException($"Не найдена вкладка для {currentAction.ControllerName}.{currentAction.ActionName}");
        }
        currentTub.IsActive = true;

        return tabs;
    }
}
