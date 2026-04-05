using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;

namespace NgSoftware.SpongeBot.Admin.Verifiers;

/// <summary>
/// Верифаер на наличие Readme
/// </summary>
public class ReadmeVerifier : IVerifier
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; } = new("9e596562-3671-429b-abf4-d3fd4d2e506d");

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = "Присутствует Readme.md";

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; } = "☕";
}

