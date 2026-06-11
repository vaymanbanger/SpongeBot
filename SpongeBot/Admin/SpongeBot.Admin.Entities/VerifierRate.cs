namespace NgSoftware.SpongeBot.Admin.Entities;

/// <summary>
/// Итоговая оценка верификации задания
/// </summary>
public enum VerifierRate
{
    /// <summary>
    /// Проверка пройдена успешно
    /// </summary>
    Success = 1,

    /// <summary>
    /// Проверка не пройдена
    /// </summary>
    Failed = 2
}