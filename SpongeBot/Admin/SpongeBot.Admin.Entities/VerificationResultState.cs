namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Результат верификации для конкретного верифаера
/// </summary>
public enum VerificationResultState
{
    /// <summary>
    /// Неизвестное состояние
    /// </summary>
    Unknown,

    /// <summary>
    /// В процессе
    /// </summary>
    InProgress,

    /// <summary>
    /// Выполнен
    /// </summary>
    Completed,

    /// <summary>
    /// Не пройден
    /// </summary>
    Failed
}
