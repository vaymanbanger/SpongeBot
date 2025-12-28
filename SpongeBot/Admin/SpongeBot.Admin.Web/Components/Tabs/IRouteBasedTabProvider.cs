using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs;

/// <summary>
/// Провайдер вкладок на основе маршрута
/// </summary>
public interface IRouteBasedTabProvider
{
    /// <summary>
    /// Попытается создать список вкладок для <paramref name="route"/>
    /// </summary>
    /// <param name="route">Текущий маршрут</param>
    /// <param name="tabs">Список вкладок для маршрута</param>
    /// <returns>Если провайдер применим к <paramref name="route"/> - вернёт <c>true</c> и список вкладок для маршрута,
    /// если провайдер не применим к <paramref name="route"/> - вернёт <c>false</c> и <paramref name="tabs"/> будет равен null</returns>
    bool TryProvideTabsForRoute(string route, out List<TabModel>? tabs);
}
