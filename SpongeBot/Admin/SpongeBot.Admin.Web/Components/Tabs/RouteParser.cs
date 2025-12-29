using System.Text.RegularExpressions;

namespace NgSoftware.SpongeBot.Admin.Web.Components.Tabs;

/// <summary>
/// Класс регулярных выражений
/// </summary>
public partial class RouteParser
{
    [GeneratedRegex(@"\/group\/(\d+)")]
    public static partial Regex GroupIdRegex();
}
