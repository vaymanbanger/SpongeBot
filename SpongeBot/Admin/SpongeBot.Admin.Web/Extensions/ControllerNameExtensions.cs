using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Web.Components.SharedModels;

namespace NgSoftware.SpongeBot.Admin.Web.Extensions;

/// <summary>
/// Расширения для работы с именами контроллеров и создания ActionLink
/// </summary>
public static class ControllerNameExtensions
{
    /// <summary>
    /// Получает базовое имя контроллера без суффикса "Controller"
    /// </summary>
    public static string GetBaseControllerName<TController>() where TController : Controller
    {
        var name = typeof(TController).Name;
        return name.EndsWith("Controller", StringComparison.OrdinalIgnoreCase)
            ? name[..^"Controller".Length]
            : name;
    }

    /// <summary>
    /// Создает ActionLink с правильным именем контроллера
    /// </summary>
    public static ActionLink CreateActionLink<TController>(string actionName, object? routeValues = null)
        where TController : Controller
    {
        return new ActionLink(GetBaseControllerName<TController>(), actionName)
        {
            RouteValues = routeValues
        };
    }
}
