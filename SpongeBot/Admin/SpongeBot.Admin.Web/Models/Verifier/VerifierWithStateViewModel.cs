namespace NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

/// <summary>
/// Модель верифаера с состоянием
/// </summary>
public class VerifierWithStateViewModel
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

    /// <summary>
    /// Цвет
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Состояние верификации
    /// </summary>
    public string VerificationState { get; set; } = string.Empty;
}
