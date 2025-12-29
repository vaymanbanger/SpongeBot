using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;
using NgSoftware.SpongeBot.Admin.Web.Controllers;
using NgSoftware.SpongeBot.Admin.Web.Extensions;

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

        if (match.Groups.Count <= 1
            || !int.TryParse(match.Groups[1].Value, out var groupId))
        {
            throw new InvalidOperationException("Не удалось получить идентификатор группы из маршрута");
        }

        tabs =
        [
            new()
            {
                DisplayText = "Ведомость",
                ActionLink = ControllerNameExtensions.CreateActionLink<GroupController>(
                    nameof(GroupController.Details),
                    new { groupId = groupId }
                )
            },

            new()
            {
                DisplayText = "Участники",
                ActionLink = ControllerNameExtensions.CreateActionLink<LearnerController>(
                    nameof(LearnerController.Index),
                    new { groupId = groupId }
                )
            },

            new()
            {
                DisplayText = "Настройки",
                ActionLink = ControllerNameExtensions.CreateActionLink<GroupController>(
                    nameof(GroupController.Settings),
                    new { groupId = groupId }
                )
            }
        ];

        return true;
    }
}
