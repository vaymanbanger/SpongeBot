namespace SpongeBot.Admin.Verifiers.Contracts;

/// <summary>
/// Сущность верифаера
/// </summary>
public interface IVerifier
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; }
}
