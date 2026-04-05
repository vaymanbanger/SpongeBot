namespace NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

/// <summary>
/// Модель верифаера
/// </summary>
public class VerifierViewModel
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Иконка
    /// </summary>
    public string Icon { get; set; } = string.Empty;
}
