using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;
using NgSoftware.SpongeBot.Admin.Web.Controllers;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Providers;

/// <summary>
/// Провайдер вкладок для страниц конкретной группы
/// </summary>
public sealed class GroupDetailProvider : IRouteBasedTabProvider
{
    bool IRouteBasedTabProvider.TryProvideTabsForRoute(string route, out List<TabModel>? tabs)
    {
        tabs = null;
        var match = RouteParser.GroupIdRegex().Match(route);
        if (!match.Success)
        {
            return false;
        }

        if (!int.TryParse(match.Groups[1].Value, out var groupId))
        {
            throw new InvalidOperationException("Не удалось получить идентификатор группы из маршрута");
        }

        tabs =
        [
            new() { DisplayText = "Ведомость" },

            new()
            {
                DisplayText = "Участники",
                ActionLink = new(nameof(LearnerController), nameof(LearnerController.Index))
                {
                    RouteValues = new {groupId = groupId}
                }
            },

            new()
            {
                DisplayText = "Настройки",
                ActionLink = new(nameof(GroupController), nameof(GroupController.Settings))
                {
                    RouteValues = new {groupId = groupId}
                }
            }
        ];

        return true;
    }
}
