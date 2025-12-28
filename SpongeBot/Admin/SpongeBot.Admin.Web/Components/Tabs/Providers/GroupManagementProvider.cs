using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;
using NgSoftware.SpongeBot.Admin.Web.Controllers;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Providers;

/// <summary>
/// Провайдер вкладок для страниц управления списками групп
/// </summary>
public sealed class GroupManagementProvider : IRouteBasedTabProvider
{
    bool IRouteBasedTabProvider.TryProvideTabsForRoute(string route, out List<TabModel>? tabs)
    {
        tabs = null;
        if (!route.StartsWith("/group") || RouteParser.GroupIdRegex().IsMatch(route))
        {
            return false;
        }
        tabs =
        [
            new() { DisplayText = "Активные", ActionLink = new(nameof(GroupController), nameof(GroupController.Index)) },

            new() { DisplayText = "Архив", ActionLink = new(nameof(GroupController), nameof(GroupController.Archive)) },

            new() { DisplayText = "Запросы на создание", ActionLink = new(nameof(GroupController), nameof(GroupController.Index)) }
        ];

        return true;
    }


}
