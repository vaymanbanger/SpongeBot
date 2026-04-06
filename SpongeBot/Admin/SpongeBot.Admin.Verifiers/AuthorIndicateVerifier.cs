using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;

namespace NgSoftware.SpongeBot.Admin.Verifiers;

/// <summary>
/// Верифаер на наличие указания автора и задания
/// </summary>
public class AuthorIndicateVerifier : IVerifier, IVerifiersAnchor
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; } = new("a3104e1f-0144-4500-a7c0-7fd94edfdc57");

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = "Указаны автор и задание";

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; } = "⛄";
}
