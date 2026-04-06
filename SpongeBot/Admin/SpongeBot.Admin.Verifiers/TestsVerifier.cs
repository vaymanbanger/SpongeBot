using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;

namespace NgSoftware.SpongeBot.Admin.Verifiers;

/// <summary>
/// Верифаер на покрытие тестами не ниже 88%
/// </summary>
public class TestsVerifier : IVerifier
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; } = new("8d7cfe3d-06f6-425e-8720-4e8b0040e145");

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = "Покрытие тестами не ниже 88%";

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; } = "⛅";
}
