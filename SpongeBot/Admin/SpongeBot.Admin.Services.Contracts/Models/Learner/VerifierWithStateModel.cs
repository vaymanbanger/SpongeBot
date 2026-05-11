using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Модель верификатора с состоянием
/// </summary>
public class VerifierWithStateModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Имя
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
    public VerificationResultState VerificationState { get; set; }
}
