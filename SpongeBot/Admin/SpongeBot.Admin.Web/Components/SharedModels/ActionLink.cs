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

    /// <summary>
    /// Сравнивает объекты <see cref="ActionLink"/> по названию контроллера и действия
    /// </summary>
    /// <param name="other">Другой объект</param>
    /// <returns>Если равны - <c>true</c>, иначе <c>false</c></returns>
    /// <remarks>Объекты не сравниваются по типу и параметрам пути</remarks>
    public bool IsSameAction(ActionLink other)
    {
        return string.Equals(ControllerName, other.ControllerName, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(ActionName, other.ActionName, StringComparison.OrdinalIgnoreCase);
    }
}
