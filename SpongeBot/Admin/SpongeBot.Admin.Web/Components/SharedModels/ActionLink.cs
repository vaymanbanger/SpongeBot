namespace NgSoftware.SpongeBot.Admin.Web.Components.SharedModels;

/// <summary>
/// Ссылка на действие контроллера
/// </summary>
/// <param name="ControllerName">Название контроллера</param>
/// <param name="ActionName">Название действия контроллера</param>
public record ActionLink(string ControllerName, string ActionName)
{
    /// <summary>
    /// Параметры пути
    /// </summary>
    public object? RouteValues { get; set; }
}
