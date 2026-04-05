using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;

namespace NgSoftware.SpongeBot.Admin.Verifiers;

/// <summary>
/// Верифаер на компиляцию проекта
/// </summary>
public class CompilationVerifier : IVerifier
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; } = new("ffa39e08-d596-46d4-9ce1-44aec635a3ad");

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = "Проект компилируется";

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; } = "⚡";
}
