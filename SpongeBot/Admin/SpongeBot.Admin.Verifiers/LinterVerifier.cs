using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;

namespace NgSoftware.SpongeBot.Admin.Verifiers;

/// <summary>
/// Верифаер на отсутствие ошибок линтера
/// </summary>
public class LinterVerifier : IVerifier
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; } = new("500559ac-2f6a-42a3-b3f2-f99f1d38dedd");

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = "Нет ошибок линтера";

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; } = "⌛";
}
