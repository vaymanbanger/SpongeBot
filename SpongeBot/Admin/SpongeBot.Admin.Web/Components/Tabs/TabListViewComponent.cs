using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Web.Components.Tabs.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs;

/// <summary>
/// Компонент списка вкладок
/// </summary>
public sealed class TabListViewComponent : ViewComponent
{
    private readonly TabGroupContext tabGroupContext;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="TabListViewComponent"/>
    /// </summary>
    public TabListViewComponent(TabGroupContext tabContext)
    {
        tabGroupContext = tabContext;
    }

    /// <summary>
    /// Вызывает компонент <see cref="TabListViewComponent"/>
    /// </summary>
    public IViewComponentResult Invoke()
    {
        var controllerName = ViewContext.RouteData.Values["controller"]?.ToString() ?? string.Empty;
        var actionName = ViewContext.RouteData.Values["action"]?.ToString() ?? string.Empty;
        var currentRoute = ViewContext.HttpContext.Request.Path.Value ?? string.Empty;
        var tabs = tabGroupContext.GetTabListForCurrentRoute(currentRoute, new(controllerName, actionName));
        var tabListModel = new TabListModel { Tabs = tabs };
        return View(tabListModel);
    }
}
