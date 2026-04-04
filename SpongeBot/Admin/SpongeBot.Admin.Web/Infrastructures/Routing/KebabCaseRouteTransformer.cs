namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures.Routing;

/// <summary>
/// Трансформер маршрутов для преобразования PascalCase/camelCase в kebab-case (все буквы нижнего регистра, слова разделены дефисами)
/// </summary>
/// <remarks>
/// Используется для автоматического преобразования названий контроллеров и экшенов в URL.
/// </remarks>
public class KebabCaseRouteTransformer : IOutboundParameterTransformer
{
    /// <summary>
    /// Преобразует входящее значение в kebab-case (нижний регистр с дефисами)
    /// </summary>
    /// <param name="value">название контроллера или экшена</param>
    public string? TransformOutbound(object? value)
    {
        if (value == null)
        {
            return null;
        }

        var str = value.ToString();
        if (string.IsNullOrEmpty(str))
        {
            return str;
        }

        if (str.EndsWith("Controller", StringComparison.OrdinalIgnoreCase))
        {
            str = str[..^10];
        }

        return ToKebabCase(str);
    }

    private static string ToKebabCase(string input)
    {
        return string.Concat(input.Select((c, i) =>
                char.IsUpper(c) && i > 0
                    ? $"-{char.ToLowerInvariant(c)}"
                    : char.ToLowerInvariant(c).ToString()
            )
        );
    }
}
