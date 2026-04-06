namespace NgSoftware.SpongeBot.Admin.Verifiers.Contracts;

/// <summary>
/// Сущность верифаера
/// </summary>
public interface IVerifier
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; }
}
